using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Dashboard.Views;

/// <summary>
/// Simple modal prompt for creating a new workspace: a required name, and a
/// "copy from" pick (defaulted to the DefaultWorkspace system template).
/// The template itself is never editable through the app — it only ever
/// appears here as a copy source.
/// </summary>
public partial class AddWorkspaceDialog : Window
{
    // Same dark-titlebar trick MainWindow uses — the native Windows title bar
    // ignores our app theme entirely unless told to use immersive dark mode.
    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    public const string DefaultWorkspaceTemplateName = "DefaultWorkspace";

    private readonly List<string> _existingNames;

    public string WorkspaceName { get; private set; } = string.Empty;
    public string CopyFromName { get; private set; } = DefaultWorkspaceTemplateName;

    public AddWorkspaceDialog(IEnumerable<string> existingWorkspaceNames)
    {
        InitializeComponent();

        SourceInitialized += (_, _) =>
        {
            var handle = new WindowInteropHelper(this).Handle;
            if (handle != IntPtr.Zero)
            {
                int useDarkMode = 1;
                DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
            }
        };

        _existingNames = existingWorkspaceNames?.ToList() ?? new List<string>();
        if (!_existingNames.Any(n => n.Equals(DefaultWorkspaceTemplateName, StringComparison.OrdinalIgnoreCase)))
            _existingNames.Insert(0, DefaultWorkspaceTemplateName);

        foreach (var name in _existingNames)
            CmbCopyFrom.Items.Add(name);

        var defaultIndex = _existingNames.FindIndex(n => n.Equals(DefaultWorkspaceTemplateName, StringComparison.OrdinalIgnoreCase));
        CmbCopyFrom.SelectedIndex = defaultIndex >= 0 ? defaultIndex : 0;

        Loaded += (_, _) => TxtWorkspaceName.Focus();
    }

    private void BtnCreate_Click(object sender, RoutedEventArgs e)
    {
        var name = TxtWorkspaceName.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Enter a name for the new workspace.");
            return;
        }

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            ShowError("Workspace name contains characters that aren't allowed in a file name.");
            return;
        }

        if (name.Equals(DefaultWorkspaceTemplateName, StringComparison.OrdinalIgnoreCase))
        {
            ShowError($"\"{DefaultWorkspaceTemplateName}\" is the system template and can't be used as a workspace name.");
            return;
        }

        if (_existingNames.Any(n => n.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError($"A workspace named \"{name}\" already exists. Choose a different name.");
            return;
        }

        WorkspaceName = name;
        CopyFromName = CmbCopyFrom.SelectedItem as string ?? DefaultWorkspaceTemplateName;

        DialogResult = true;
        Close();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void ShowError(string message)
    {
        TxtError.Text = message;
        TxtError.Visibility = Visibility.Visible;
    }
}
