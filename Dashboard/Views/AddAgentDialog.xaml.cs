using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Dashboard.Views;

/// <summary>
/// Simple modal prompt for creating a new agent: a required, unique name, and a
/// "copy from" pick (defaulted to the DefaultAgent system template, but any other
/// existing agent's config can be copied instead). Mirrors AddWorkspaceDialog's
/// name + copy-from pattern exactly.
/// </summary>
public partial class AddAgentDialog : Window
{
    // Same dark-titlebar trick MainWindow/AddWorkspaceDialog use — the native Windows
    // title bar ignores our app theme entirely unless told to use immersive dark mode.
    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    public const string DefaultAgentTemplateName = "DefaultAgent";

    private readonly List<string> _existingNames;

    public string AgentName { get; private set; } = string.Empty;
    public string CopyFromName { get; private set; } = DefaultAgentTemplateName;

    public AddAgentDialog(IEnumerable<string> existingAgentNames)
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

        _existingNames = existingAgentNames?.ToList() ?? new List<string>();
        if (!_existingNames.Any(n => n.Equals(DefaultAgentTemplateName, StringComparison.OrdinalIgnoreCase)))
            _existingNames.Insert(0, DefaultAgentTemplateName);

        foreach (var name in _existingNames)
            CmbCopyFrom.Items.Add(name);

        var defaultIndex = _existingNames.FindIndex(n => n.Equals(DefaultAgentTemplateName, StringComparison.OrdinalIgnoreCase));
        CmbCopyFrom.SelectedIndex = defaultIndex >= 0 ? defaultIndex : 0;

        Loaded += (_, _) => TxtAgentName.Focus();
    }

    private void BtnCreate_Click(object sender, RoutedEventArgs e)
    {
        var name = TxtAgentName.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Enter a name for the new agent.");
            return;
        }

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            ShowError("Agent name contains characters that aren't allowed in a file name.");
            return;
        }

        if (name.Equals(DefaultAgentTemplateName, StringComparison.OrdinalIgnoreCase))
        {
            ShowError($"\"{DefaultAgentTemplateName}\" is the system template and can't be used as an agent name.");
            return;
        }

        if (_existingNames.Any(n => n.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError($"An agent named \"{name}\" already exists. Agent names must be unique across every workspace. Choose a different name.");
            return;
        }

        AgentName = name;
        CopyFromName = CmbCopyFrom.SelectedItem as string ?? DefaultAgentTemplateName;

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
