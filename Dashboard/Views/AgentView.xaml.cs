using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Dashboard.Models;
using Dashboard.Services.Storage;
using Dashboard.ViewModels;

namespace Dashboard.Views;

public partial class AgentView : UserControl
{
    private bool _isIdentityOpen;
    private bool _isSettingsOpen;
    private bool _isBackchannelOpen;

    // MessagesList (RichTextBox) live-render state: one Paragraph per ChatMessage, kept in sync
    // via that message's PropertyChanged rather than data-binding (RichTextBox/FlowDocument can't
    // bind an ItemTemplate the way ListBox could).
    private readonly Dictionary<ChatMessage, Paragraph> _messageParagraphs = new();
    private const int MaxVisibleMessages = 300;
    private const int TrimBatchSize = 50;
    private Brush? _roleBrush;
    private Brush? _thinkingBrush;
    private Brush? _textBrush;

    // BackchannelList (RichTextBox) live-render state - same pattern as MessagesList above, kept
    // as a separate dictionary/constants since the two transcripts are independent controls.
    private readonly Dictionary<ChatMessage, Paragraph> _backchannelParagraphs = new();
    private static readonly Brush BackchannelTextBrush = CreateFrozenBrush(0xE5, 0xE7, 0xEB);

    private static Brush CreateFrozenBrush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    // Calling RichTextBox.ScrollToEnd() right after adding/mutating a Paragraph can run before
    // WPF's own layout pass has caught up with the new content (Dispatcher's default "Normal"
    // priority is actually higher than the Render/layout priority), so it scrolls against a
    // stale extent and lands short of the true bottom - looks like it "scrolled to the top of
    // the last message" instead of past it. Queuing at ContextIdle (below Render/Loaded/Input)
    // makes it run only once layout has settled, which fixes that without touching anything else.
    private void ScrollTranscriptToEnd(RichTextBox box)
    {
        Dispatcher.InvokeAsync(() => box.ScrollToEnd(), DispatcherPriority.ContextIdle);
    }

    public AgentView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is AgentViewModel oldVm)
        {
            oldVm.Messages.CollectionChanged -= OnMessagesCollectionChanged;
            oldVm.BackchannelMessages.CollectionChanged -= OnBackchannelMessagesCollectionChanged;
        }

        if (e.NewValue is AgentViewModel newVm)
        {
            newVm.Messages.CollectionChanged += OnMessagesCollectionChanged;
            newVm.BackchannelMessages.CollectionChanged += OnBackchannelMessagesCollectionChanged;
        }

        RebuildMessagesDocument(e.NewValue as AgentViewModel);
        RebuildBackchannelDocument(e.NewValue as AgentViewModel);

        BindCurrentAgent();
    }

    private void OnMessagesCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                if (e.NewItems != null)
                {
                    foreach (ChatMessage msg in e.NewItems)
                    {
                        AppendMessageParagraph(msg);
                    }
                    ScrollTranscriptToEnd(MessagesList);
                }
                break;

            case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                if (e.OldItems != null)
                {
                    foreach (ChatMessage msg in e.OldItems)
                    {
                        RemoveMessageParagraph(msg);
                    }
                }
                break;

            case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                RebuildMessagesDocument(DataContext as AgentViewModel);
                break;
        }
    }

    private void RebuildMessagesDocument(AgentViewModel? vm)
    {
        foreach (var msg in _messageParagraphs.Keys.ToList())
        {
            msg.PropertyChanged -= OnChatMessagePropertyChanged;
        }
        _messageParagraphs.Clear();
        MessagesList.Document.Blocks.Clear();

        if (vm == null) return;

        foreach (var msg in vm.Messages)
        {
            AppendMessageParagraph(msg);
        }

        ScrollTranscriptToEnd(MessagesList);
    }

    private void AppendMessageParagraph(ChatMessage msg)
    {
        _roleBrush ??= (Brush)FindResource("TextMuted");
        _thinkingBrush ??= (Brush)FindResource("AccentBlue");
        _textBrush ??= (Brush)FindResource("TextPrimary");

        var paragraph = new Paragraph { Margin = new Thickness(0, 0, 0, 14), Tag = msg };
        MessagesList.Document.Blocks.Add(paragraph);
        _messageParagraphs[msg] = paragraph;

        msg.PropertyChanged += OnChatMessagePropertyChanged;

        RefreshMessageParagraph(msg);
        TrimMessagesIfNeeded();
    }

    private void RemoveMessageParagraph(ChatMessage msg)
    {
        if (_messageParagraphs.TryGetValue(msg, out var paragraph))
        {
            msg.PropertyChanged -= OnChatMessagePropertyChanged;
            MessagesList.Document.Blocks.Remove(paragraph);
            _messageParagraphs.Remove(msg);
        }
    }

    private void OnChatMessagePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender is ChatMessage msg)
        {
            Dispatcher.Invoke(() => RefreshMessageParagraph(msg));
        }
    }

    // Rebuilds one message's paragraph content from its current state. Cheap enough to redo in
    // full on every change (role/thinking-status/text) rather than tracking individual Run refs.
    private void RefreshMessageParagraph(ChatMessage msg)
    {
        if (!_messageParagraphs.TryGetValue(msg, out var paragraph)) return;

        paragraph.Inlines.Clear();

        paragraph.Inlines.Add(new Run(msg.Role) { FontWeight = FontWeights.Bold, FontSize = 11, Foreground = _roleBrush });
        paragraph.Inlines.Add(new LineBreak());

        if (msg.IsThinking)
        {
            paragraph.Inlines.Add(new Run($"● {msg.ThinkingStatus}") { FontWeight = FontWeights.SemiBold, FontSize = 11, Foreground = _thinkingBrush });
            paragraph.Inlines.Add(new LineBreak());
        }

        if (msg.Attachments is { Count: > 0 })
        {
            var names = string.Join("   ", msg.Attachments.Select(a => $"📎 {a.DisplayName}"));
            paragraph.Inlines.Add(new Run(names) { FontSize = 11, Foreground = _roleBrush });
            paragraph.Inlines.Add(new LineBreak());
        }

        paragraph.Inlines.Add(new Run(msg.Text) { FontSize = 13, Foreground = _textBrush });

        // Follow the growing tail during streaming (many Text updates per reply), not just the
        // one scroll fired when the message was first (still empty) added - otherwise the view
        // stays pinned at the top of the newest message while its content grows past the bottom
        // of the viewport. Only when it's actually the last message, so an update to an older
        // one (unlikely today, but the dictionary makes it possible) never yanks the view down.
        if (MessagesList.Document.Blocks.LastBlock == paragraph)
        {
            ScrollTranscriptToEnd(MessagesList);
        }
    }

    private void TrimMessagesIfNeeded()
    {
        var blocks = MessagesList.Document.Blocks;
        if (blocks.Count <= MaxVisibleMessages) return;

        foreach (var block in blocks.Take(TrimBatchSize).ToList())
        {
            if (block is Paragraph { Tag: ChatMessage msg })
            {
                msg.PropertyChanged -= OnChatMessagePropertyChanged;
                _messageParagraphs.Remove(msg);
            }
            blocks.Remove(block);
        }
    }

    private void OnBackchannelMessagesCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                if (e.NewItems != null)
                {
                    foreach (ChatMessage msg in e.NewItems)
                    {
                        AppendBackchannelParagraph(msg);
                    }
                    ScrollTranscriptToEnd(BackchannelList);
                }
                break;

            case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                if (e.OldItems != null)
                {
                    foreach (ChatMessage msg in e.OldItems)
                    {
                        RemoveBackchannelParagraph(msg);
                    }
                }
                break;

            case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                RebuildBackchannelDocument(DataContext as AgentViewModel);
                break;
        }
    }

    private void RebuildBackchannelDocument(AgentViewModel? vm)
    {
        foreach (var msg in _backchannelParagraphs.Keys.ToList())
        {
            msg.PropertyChanged -= OnBackchannelChatMessagePropertyChanged;
        }
        _backchannelParagraphs.Clear();
        BackchannelList.Document.Blocks.Clear();

        if (vm == null) return;

        foreach (var msg in vm.BackchannelMessages)
        {
            AppendBackchannelParagraph(msg);
        }

        ScrollTranscriptToEnd(BackchannelList);
    }

    private void AppendBackchannelParagraph(ChatMessage msg)
    {
        _roleBrush ??= (Brush)FindResource("TextMuted");
        _thinkingBrush ??= (Brush)FindResource("AccentBlue");

        var paragraph = new Paragraph { Margin = new Thickness(0, 0, 0, 10), Tag = msg };
        BackchannelList.Document.Blocks.Add(paragraph);
        _backchannelParagraphs[msg] = paragraph;

        msg.PropertyChanged += OnBackchannelChatMessagePropertyChanged;

        RefreshBackchannelParagraph(msg);
        TrimBackchannelMessagesIfNeeded();
    }

    private void RemoveBackchannelParagraph(ChatMessage msg)
    {
        if (_backchannelParagraphs.TryGetValue(msg, out var paragraph))
        {
            msg.PropertyChanged -= OnBackchannelChatMessagePropertyChanged;
            BackchannelList.Document.Blocks.Remove(paragraph);
            _backchannelParagraphs.Remove(msg);
        }
    }

    private void OnBackchannelChatMessagePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender is ChatMessage msg)
        {
            Dispatcher.Invoke(() => RefreshBackchannelParagraph(msg));
        }
    }

    // Same "cheap full rebuild per change" approach as RefreshMessageParagraph. Font/size match
    // the old bubble's TextBlocks (10pt bold role, 12pt Consolas body) rather than the main
    // chat's, since this is the raw-IO monitor, not the chat transcript.
    private void RefreshBackchannelParagraph(ChatMessage msg)
    {
        if (!_backchannelParagraphs.TryGetValue(msg, out var paragraph)) return;

        paragraph.Inlines.Clear();

        paragraph.Inlines.Add(new Run(msg.Role) { FontWeight = FontWeights.Bold, FontSize = 10, Foreground = _roleBrush });
        paragraph.Inlines.Add(new LineBreak());

        if (msg.IsThinking)
        {
            paragraph.Inlines.Add(new Run($"● {msg.ThinkingStatus}") { FontWeight = FontWeights.SemiBold, FontSize = 10, Foreground = _thinkingBrush });
            paragraph.Inlines.Add(new LineBreak());
        }

        paragraph.Inlines.Add(new Run(msg.Text) { FontSize = 12, FontFamily = new FontFamily("Consolas"), Foreground = BackchannelTextBrush });

        // Same follow-the-tail fix as RefreshMessageParagraph.
        if (BackchannelList.Document.Blocks.LastBlock == paragraph)
        {
            ScrollTranscriptToEnd(BackchannelList);
        }
    }

    private void TrimBackchannelMessagesIfNeeded()
    {
        var blocks = BackchannelList.Document.Blocks;
        if (blocks.Count <= MaxVisibleMessages) return;

        foreach (var block in blocks.Take(TrimBatchSize).ToList())
        {
            if (block is Paragraph { Tag: ChatMessage msg })
            {
                msg.PropertyChanged -= OnBackchannelChatMessagePropertyChanged;
                _backchannelParagraphs.Remove(msg);
            }
            blocks.Remove(block);
        }
    }

    private void BindCurrentAgent()
    {
        if (DataContext is AgentViewModel vm && vm.Settings != null)
        {
            ConfigEditor.Bind(
                vm.Settings,
                vm.AgentName,
                (settings, replaceService) =>
                {
                    vm.SaveConfiguration(replaceService, persistToFile: false);
                },
                onSaveRequested: () =>
                {
                    return vm.SaveConfiguration(replaceService: true, persistToFile: true);
                });
        }
    }

    private void OnToggleBackchannelClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel vm)
        {
            vm.IsBackchannelExpanded = !vm.IsBackchannelExpanded;

            if (vm.IsBackchannelExpanded)
            {
                ScrollTranscriptToEnd(BackchannelList);
            }
        }
    }

    private void OnAttachButtonClick(object sender, RoutedEventArgs e)
    {
        AttachPopup.IsOpen = !AttachPopup.IsOpen;
    }

    private async void OnSelectLocalFileClick(object sender, RoutedEventArgs e)
    {
        AttachPopup.IsOpen = false;
        await ImportAttachmentsAsync("Local", isBackchannel: false);
    }

    private async void OnSelectGoogleDriveClick(object sender, RoutedEventArgs e)
    {
        AttachPopup.IsOpen = false;
        await ImportAttachmentsAsync("GoogleDrive", isBackchannel: false);
    }

    private async void OnSelectChatGPTLibraryClick(object sender, RoutedEventArgs e)
    {
        AttachPopup.IsOpen = false;
        await ImportAttachmentsAsync("ChatGPTLibrary", isBackchannel: false);
    }

    private void OnBackchannelAttachButtonClick(object sender, RoutedEventArgs e)
    {
        BackchannelAttachPopup.IsOpen = !BackchannelAttachPopup.IsOpen;
    }

    private async void OnSelectBackchannelLocalFileClick(object sender, RoutedEventArgs e)
    {
        BackchannelAttachPopup.IsOpen = false;
        await ImportAttachmentsAsync("Local", isBackchannel: true);
    }

    private async void OnSelectBackchannelGoogleDriveClick(object sender, RoutedEventArgs e)
    {
        BackchannelAttachPopup.IsOpen = false;
        await ImportAttachmentsAsync("GoogleDrive", isBackchannel: true);
    }

    private async void OnSelectBackchannelChatGPTLibraryClick(object sender, RoutedEventArgs e)
    {
        BackchannelAttachPopup.IsOpen = false;
        await ImportAttachmentsAsync("ChatGPTLibrary", isBackchannel: true);
    }

    private async Task ImportAttachmentsAsync(string providerName, bool isBackchannel)
    {
        if (DataContext is not AgentViewModel vm) return;

        try
        {
            var provider = StorageProviderFactory.Create(providerName);
            var files = await provider.SelectFilesAsync();
            if (files != null)
            {
                foreach (var f in files)
                {
                    if (isBackchannel)
                        vm.AddBackchannelAttachment(f);
                    else
                        vm.AddAttachment(f);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), $"{providerName} Storage Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OnRemoveAttachmentClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is AttachmentItem item && DataContext is AgentViewModel vm)
        {
            vm.RemoveAttachment(item);
        }
    }

    private void OnRemoveBackchannelAttachmentClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is AttachmentItem item && DataContext is AgentViewModel vm)
        {
            vm.RemoveBackchannelAttachment(item);
        }
    }

    private async void OnInputPreviewKeyDown(object sender, KeyEventArgs e)
    {
        // 1. Paste image from clipboard
        if (e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            if (Clipboard.ContainsImage())
            {
                var bitmap = Clipboard.GetImage();
                if (bitmap != null && DataContext is AgentViewModel vm)
                {
                    e.Handled = true;
                    var item = AttachmentItem.FromClipboardBitmap(bitmap);
                    vm.AddAttachment(item);
                }
            }
            return;
        }

        // 2. Regular Enter sends; Shift+Enter creates a new line
        if (e.Key == Key.Enter)
        {
            if ((Keyboard.Modifiers & ModifierKeys.Shift) == 0)
            {
                e.Handled = true;
                if (DataContext is AgentViewModel vm && (!string.IsNullOrWhiteSpace(MessageInput.Text) || vm.PendingAttachments.Count > 0) && vm.CanSend)
                {
                    var text = MessageInput.Text;
                    MessageInput.Clear();
                    await vm.SendMessageAsync(text);
                }
            }
        }
    }

    private void OnIdentityClick(object sender, RoutedEventArgs e)
    {
        if (_isIdentityOpen)
        {
            DrawerHost.Visibility = Visibility.Collapsed;
            _isIdentityOpen = false;
        }
        else
        {
            if (DataContext is AgentViewModel vm)
                vm.RefreshFromDisk();

            BindCurrentAgent();
            ConfigEditor.ShowIdentityMode(true);
            DrawerHost.Visibility = Visibility.Visible;
            _isIdentityOpen = true;
            _isSettingsOpen = false;
        }
    }

    private void OnSettingsClick(object sender, RoutedEventArgs e)
    {
        if (_isSettingsOpen)
        {
            DrawerHost.Visibility = Visibility.Collapsed;
            _isSettingsOpen = false;
        }
        else
        {
            if (DataContext is AgentViewModel vm)
                vm.RefreshFromDisk();

            BindCurrentAgent();
            ConfigEditor.ShowIdentityMode(false);
            DrawerHost.Visibility = Visibility.Visible;
            _isSettingsOpen = true;
            _isIdentityOpen = false;
        }
    }

    private async void OnSendClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel vm && (!string.IsNullOrWhiteSpace(MessageInput.Text) || vm.PendingAttachments.Count > 0))
        {
            var text = MessageInput.Text;
            MessageInput.Clear();
            await vm.SendMessageAsync(text);
        }
    }

    private async void OnSendBackchannelClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel vm && (!string.IsNullOrWhiteSpace(BackchannelInput.Text) || vm.PendingBackchannelAttachments.Count > 0))
        {
            var text = BackchannelInput.Text;
            BackchannelInput.Clear();
            await vm.SendBackchannelMessageAsync(text);
        }
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel vm)
            vm.Stop();
    }

    private void OnInputKeyDown(object sender, KeyEventArgs e)
    {
        // Handled via PreviewKeyDown above
    }

/*     private async void OnInputKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0)
        {
            e.Handled = true;
            if (DataContext is AgentViewModel vm && (!string.IsNullOrWhiteSpace(MessageInput.Text) || vm.PendingAttachments.Count > 0) && vm.CanSend)
            {
                var text = MessageInput.Text;
                MessageInput.Clear();
                await vm.SendMessageAsync(text);
            }
        }
    }
 */
    private async void OnBackchannelInputKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0)
        {
            e.Handled = true;
            if (DataContext is AgentViewModel vm && (!string.IsNullOrWhiteSpace(BackchannelInput.Text) || vm.PendingBackchannelAttachments.Count > 0) && vm.CanSendBackchannel)
            {
                var text = BackchannelInput.Text;
                BackchannelInput.Clear();
                await vm.SendBackchannelMessageAsync(text);
            }
        }
    }

    private void OnClearClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel vm)
            vm.ClearTranscript();
    }

    private void OnErrorDismissClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel vm)
            vm.DismissError();
    }
}