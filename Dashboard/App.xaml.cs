using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using Microsoft.Win32;
using Dashboard.ViewModels;
using Dashboard.Views;

namespace Dashboard;

public partial class App : Application
{
    private MainWindowViewModel? _mainViewModel;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        if (!EnsureValidRootPath())
        {
            Shutdown();
            return;
        }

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

    private static bool EnsureValidRootPath()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var checks = new[]
        {
            Path.Combine(baseDir, "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "Dashboard", "appsettings.json")
        };

        var settingsPath = checks.FirstOrDefault(File.Exists)
            ?? Path.Combine(baseDir, "appsettings.json");

        JsonObject json;
        if (File.Exists(settingsPath))
        {
            try
            {
                json = JsonNode.Parse(File.ReadAllText(settingsPath))?.AsObject() ?? new JsonObject();
            }
            catch
            {
                json = new JsonObject();
            }
        }
        else
        {
            var examplePath = Path.Combine(baseDir, "appsettings.example.json");
            if (File.Exists(examplePath))
            {
                json = JsonNode.Parse(File.ReadAllText(examplePath))?.AsObject() ?? new JsonObject();
            }
            else
            {
                json = new JsonObject
                {
                    ["RootPath"] = ".",
                    ["AgentTemplatePath"] = "AgentTemplate.json"
                };
            }
        }

        var currentRoot = json["RootPath"]?.GetValue<string>()?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(currentRoot) && currentRoot != "." && IsValidFlightDeckRoot(currentRoot))
        {
            return true;
        }

        var detectedRoot = TryDetectRoot(baseDir);
        if (detectedRoot is not null)
        {
            SaveRootPath(settingsPath, json, detectedRoot);
            return true;
        }

        var dialog = new OpenFolderDialog
        {
            Title = "Select your FlightDeck root folder (containing Jobs and Lesson)"
        };

        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.FolderName))
        {
            SaveRootPath(settingsPath, json, dialog.FolderName);
            return true;
        }

        return false;
    }

    private static string? TryDetectRoot(string startDir)
    {
        var dir = new DirectoryInfo(startDir);
        while (dir is not null)
        {
            if (IsValidFlightDeckRoot(dir.FullName))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }
        return null;
    }

    private static bool IsValidFlightDeckRoot(string path)
    {
        return Directory.Exists(path)
            && Directory.Exists(Path.Combine(path, "Jobs"))
            && Directory.Exists(Path.Combine(path, "Lesson"));
    }

    private static void SaveRootPath(string settingsPath, JsonObject json, string rootPath)
    {
        json["RootPath"] = rootPath.Replace('\\', '/');
        if (json["AgentTemplatePath"] is null)
        {
            json["AgentTemplatePath"] = "AgentTemplate.json";
        }
        File.WriteAllText(settingsPath, json.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    }
}
