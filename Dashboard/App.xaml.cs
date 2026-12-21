using System.Windows;
using Dashboard.ViewModels;
using Dashboard.Views;

namespace Dashboard;

public partial class App : Application
{
    private MainWindowViewModel? _mainViewModel;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _mainViewModel = new MainWindowViewModel();
        var mainWindow = new MainWindow
        {
            DataContext = _mainViewModel
        };

        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mainViewModel?.Dispose();
        base.OnExit(e);
    }
}