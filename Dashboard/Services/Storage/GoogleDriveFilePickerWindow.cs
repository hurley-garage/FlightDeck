using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DriveFile = Google.Apis.Drive.v3.Data.File;

namespace Dashboard.Services.Storage;

internal sealed class GoogleDriveFilePickerWindow : Window
{
    private readonly TextBox _searchBox;
    private readonly ListBox _fileList;
    private readonly TextBlock _statusText;
    private readonly List<DriveFile> _allFiles;

    public IReadOnlyList<DriveFile> SelectedFiles { get; private set; } = Array.Empty<DriveFile>();

    public GoogleDriveFilePickerWindow(IReadOnlyList<DriveFile> files)
    {
        _allFiles = files.ToList();

        Title = "Google Drive Files";
        Width = 760;
        Height = 560;
        MinWidth = 600;
        MinHeight = 420;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = new SolidColorBrush(Color.FromRgb(30, 30, 30));
        Foreground = Brushes.White;

        var root = new Grid { Margin = new Thickness(14) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var searchPanel = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
        _searchBox = new TextBox
        {
            Height = 32,
            Padding = new Thickness(8, 5, 8, 5),
            Background = new SolidColorBrush(Color.FromRgb(45, 45, 48)),
            Foreground = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(63, 63, 70)),
            ToolTip = "Filter Google Drive files by name"
        };
        _searchBox.TextChanged += (_, _) => RefreshFileList();
        searchPanel.Children.Add(_searchBox);
        Grid.SetRow(searchPanel, 0);
        root.Children.Add(searchPanel);

        _fileList = new ListBox
        {
            SelectionMode = SelectionMode.Multiple,
            Background = new SolidColorBrush(Color.FromRgb(37, 37, 38)),
            Foreground = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(63, 63, 70)),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(4)
        };
        _fileList.MouseDoubleClick += (_, _) => ConfirmSelection();
        Grid.SetRow(_fileList, 1);
        root.Children.Add(_fileList);

        var bottom = new Grid { Margin = new Thickness(0, 10, 0, 0) };
        bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        _statusText = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(160, 160, 160))
        };
        Grid.SetColumn(_statusText, 0);
        bottom.Children.Add(_statusText);

        var cancelButton = CreateButton("Cancel");
        cancelButton.Click += (_, _) => DialogResult = false;
        Grid.SetColumn(cancelButton, 1);
        bottom.Children.Add(cancelButton);

        var selectButton = CreateButton("Select");
        selectButton.Margin = new Thickness(8, 0, 0, 0);
        selectButton.Background = new SolidColorBrush(Color.FromRgb(0, 122, 204));
        selectButton.Click += (_, _) => ConfirmSelection();
        Grid.SetColumn(selectButton, 2);
        bottom.Children.Add(selectButton);

        Grid.SetRow(bottom, 2);
        root.Children.Add(bottom);

        Content = root;
        RefreshFileList();
    }

    private static Button CreateButton(string text)
    {
        return new Button
        {
            Content = text,
            MinWidth = 85,
            Height = 32,
            Padding = new Thickness(12, 4, 12, 4),
            Background = new SolidColorBrush(Color.FromRgb(45, 45, 48)),
            Foreground = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(63, 63, 70)),
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand
        };
    }

    private void RefreshFileList()
    {
        var search = _searchBox.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(search)
            ? _allFiles
            : _allFiles.Where(file =>
                !string.IsNullOrWhiteSpace(file.Name)
                && file.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

        _fileList.Items.Clear();
        foreach (var file in filtered)
        {
            _fileList.Items.Add(new GoogleDriveFileListItem(file));
        }

        _statusText.Text = $"{filtered.Count} file(s) shown • {_fileList.SelectedItems.Count} selected";
        _fileList.SelectionChanged -= FileList_SelectionChanged;
        _fileList.SelectionChanged += FileList_SelectionChanged;
    }

    private void FileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _statusText.Text = $"{_fileList.Items.Count} file(s) shown • {_fileList.SelectedItems.Count} selected";
    }

    private void ConfirmSelection()
    {
        SelectedFiles = _fileList.SelectedItems
            .OfType<GoogleDriveFileListItem>()
            .Select(item => item.File)
            .ToList();

        if (SelectedFiles.Count == 0)
        {
            MessageBox.Show(
                this,
                "Select at least one Google Drive file.",
                "Google Drive",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        DialogResult = true;
    }

    private sealed class GoogleDriveFileListItem
    {
        public DriveFile File { get; }

        public GoogleDriveFileListItem(DriveFile file)
        {
            File = file;
        }

        public override string ToString()
        {
            var name = string.IsNullOrWhiteSpace(File.Name) ? "Unnamed file" : File.Name;
            var type = string.IsNullOrWhiteSpace(File.MimeType) ? "Unknown type" : File.MimeType;
            return $"{name}    [{type}]";
        }
    }
}