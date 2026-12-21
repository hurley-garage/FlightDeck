using System.Windows;
using System.Windows.Controls;
using Dashboard.ViewModels;

namespace Dashboard.Views;

public partial class WorkspaceView : UserControl
{
    public WorkspaceView()
    {
        InitializeComponent();
    }

    private void BtnAddAgent_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not WorkspaceViewModel vm) return;

        var existingNames = WorkspaceViewModel.GetExistingAgentConfigNames();
        var dialog = new AddAgentDialog(existingNames) { Owner = Window.GetWindow(this) };

        if (dialog.ShowDialog() == true)
        {
            vm.AddNewAgent(dialog.AgentName, dialog.CopyFromName);
        }
    }

    private void BtnDeleteAgent_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not WorkspaceViewModel vm) return;

        var agent = vm.SelectedAgent;
        if (agent == null) return;

        var result = MessageBox.Show(
            Window.GetWindow(this),
            $"Delete agent \"{agent.AgentName}\"?\n\nThis removes it from this workspace's tab strip and from WorkspaceConfigs\\{vm.WorkspaceTitle}.json, but its saved AgentConfigs\\{agent.ConfigFileName}.json file is kept on disk in case you want it back later.",
            "Delete Agent",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (result == MessageBoxResult.Yes)
        {
            vm.RemoveAgent(agent);
        }
    }
}
