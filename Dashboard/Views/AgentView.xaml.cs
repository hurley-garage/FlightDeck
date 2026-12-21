using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Dashboard.Models;
using Dashboard.Services.Storage;
using Dashboard.ViewModels;

namespace Dashboard.Views;

public partial class AgentView : UserControl
{
    private bool _isIdentityOpen;
    private bool _isSettingsOpen;
    private bool _isBackchannelOpen;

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

        BindCurrentAgent();
    }

    private void OnMessagesCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
        {
            Dispatcher.InvokeAsync(() => ScrollToBottom(MessagesList));
        }
    }

    private void OnBackchannelMessagesCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
        {
            Dispatcher.InvokeAsync(() => ScrollToBottom(BackchannelList));
        }
    }

    private static void ScrollToBottom(ListBox listBox)
    {
        if (VisualTreeHelper.GetChildrenCount(listBox) == 0) return;
        var border = VisualTreeHelper.GetChild(listBox, 0) as Decorator;
        if (border?.Child is ScrollViewer scrollViewer)
        {
            scrollViewer.ScrollToEnd();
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
                Dispatcher.InvokeAsync(() => ScrollToBottom(BackchannelList));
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