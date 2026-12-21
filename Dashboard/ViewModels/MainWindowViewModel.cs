using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dashboard.Engines;
using Dashboard.Models.Settings;

namespace Dashboard.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged, IDisposable
{
    private WorkspaceViewModel? _selectedWorkspace;

    public ObservableCollection<WorkspaceViewModel> Workspaces { get; } = new();

    public WorkspaceViewModel? SelectedWorkspace
    {
        get => _selectedWorkspace;
        set
        {
            if (_selectedWorkspace != value)
            {
                _selectedWorkspace = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private CancellationTokenSource? _bootCts;

    public MainWindowViewModel()
    {
        InitializeWorkspaces();
        // Default-paused on startup so fresh clones don't fire API calls
        // before credentials are configured.
    }

    public async Task RunAllWorkspacesSequentiallyAsync()
    {
        _bootCts?.Cancel();
        _bootCts?.Dispose();
        _bootCts = new CancellationTokenSource();
        var token = _bootCts.Token;

        try
        {
            foreach (var workspace in Workspaces.ToList())
            {
                if (token.IsCancellationRequested) break;
                if (workspace.IsPaused) continue;

                foreach (var agent in workspace.Agents.ToList())
                {
                    if (token.IsCancellationRequested) break;
                    if (agent.IsPaused) continue;

                    await agent.BootAgent();
                    while (agent.IsBusy && !token.IsCancellationRequested)
                    {
                        await Task.Delay(100, token);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Clean shutdown
        }
    }

    private void InitializeWorkspaces()
    {
        var rootDir = GetRootDirectory();
        var workspaceConfigsDir = Path.Combine(rootDir, "Dashboard", "WorkspaceConfigs").Replace('\\', '/');
        Directory.CreateDirectory(workspaceConfigsDir);

        var workspaceNames = LoadWorkspaceNamesFromAppSettings();
        if (workspaceNames.Count == 0)
        {
            workspaceNames.Add("Default");
        }

        foreach (var name in workspaceNames)
        {
            var wsFilePath = Path.Combine(workspaceConfigsDir, $"{name}.json").Replace('\\', '/');
            WorkspaceConfig? config = null;

            if (File.Exists(wsFilePath))
            {
                try
                {
                    var json = File.ReadAllText(wsFilePath);
                    config = JsonSerializer.Deserialize<WorkspaceConfig>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                catch
                {
                    // Fall back to empty config if file is corrupted
                }
            }

            if (config == null)
            {
                config = new WorkspaceConfig { Name = name };
                var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(wsFilePath, json);
            }

            Workspaces.Add(new WorkspaceViewModel(config));
        }

        SelectedWorkspace = Workspaces.FirstOrDefault();
    }

    private static List<string> LoadWorkspaceNamesFromAppSettings()
    {
        var names = new List<string>();
        try
        {
            var checks = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "Dashboard", "appsettings.json")
            };

            foreach (var cfg in checks)
            {
                if (File.Exists(cfg))
                {
                    var doc = JsonDocument.Parse(File.ReadAllText(cfg));
                    if (doc.RootElement.TryGetProperty("Workspaces", out var workspacesElem) &&
                        workspacesElem.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in workspacesElem.EnumerateArray())
                        {
                            if (item.TryGetProperty("Name", out var nameProp))
                            {
                                var val = nameProp.GetString();
                                if (!string.IsNullOrWhiteSpace(val))
                                    names.Add(val.Trim());
                            }
                        }
                    }
                    if (names.Count > 0) return names;
                }
            }
        }
        catch { }

        return names;
    }

    private static string GetRootDirectory()
    {
        try
        {
            var checks = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "Dashboard", "appsettings.json")
            };

            foreach (var cfg in checks)
            {
                if (File.Exists(cfg))
                {
                    var doc = JsonDocument.Parse(File.ReadAllText(cfg));
                    if (doc.RootElement.TryGetProperty("RootPath", out var elem))
                    {
                        var root = elem.GetString();
                        if (!string.IsNullOrWhiteSpace(root) && Directory.Exists(root))
                            return root.Replace('\\', '/');
                    }
                }
            }
        }
        catch { }

        return AppDomain.CurrentDomain.BaseDirectory.Replace('\\', '/');
    }

    // --- Add Workspace ---
    // Kept deliberately simple: a new workspace always starts with an empty agent
    // list, regardless of which config was picked to "copy from" (agent names have
    // to be unique, and WorkspaceConfig has nothing else worth copying yet). The
    // copy-from selection is captured for when workspace-level settings grow beyond
    // just Name + AgentNames.

    private const string DefaultWorkspaceTemplateName = "DefaultWorkspace";

    public static List<string> GetAvailableWorkspaceConfigNames()
    {
        var dir = GetWorkspaceConfigsDirectory();
        var names = new List<string>();

        if (Directory.Exists(dir))
        {
            foreach (var file in Directory.GetFiles(dir, "*.json"))
            {
                var name = Path.GetFileNameWithoutExtension(file);
                if (!string.IsNullOrWhiteSpace(name))
                    names.Add(name);
            }
        }

        if (!names.Any(n => n.Equals(DefaultWorkspaceTemplateName, StringComparison.OrdinalIgnoreCase)))
            names.Insert(0, DefaultWorkspaceTemplateName);

        return names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public WorkspaceViewModel AddWorkspace(string newName, string copyFromName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Workspace name is required.", nameof(newName));

        newName = newName.Trim();

        var workspaceConfigsDir = GetWorkspaceConfigsDirectory();
        Directory.CreateDirectory(workspaceConfigsDir);

        var newFilePath = Path.Combine(workspaceConfigsDir, $"{newName}.json").Replace('\\', '/');

        var config = new WorkspaceConfig
        {
            Name = newName,
            AgentNames = new List<string>()
        };

        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(newFilePath, json);

        AddWorkspaceToAppSettings(newName);

        var vm = new WorkspaceViewModel(config);
        Workspaces.Add(vm);
        SelectedWorkspace = vm;
        return vm;
    }

    private static void AddWorkspaceToAppSettings(string workspaceName)
    {
        try
        {
            var path = FindAppSettingsPath();
            if (path == null) return;

            var json = File.ReadAllText(path);
            var node = JsonNode.Parse(json);
            if (node == null) return;

            if (node["Workspaces"] is not JsonArray workspacesNode)
            {
                workspacesNode = new JsonArray();
                node["Workspaces"] = workspacesNode;
            }

            var alreadyListed = workspacesNode.Any(item =>
                item?["Name"]?.GetValue<string>()?.Equals(workspaceName, StringComparison.OrdinalIgnoreCase) == true);

            if (!alreadyListed)
            {
                var entry = new JsonObject { ["Name"] = workspaceName };
                workspacesNode.Add(entry);

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(path, node.ToJsonString(options));
            }
        }
        catch
        {
            // Best-effort: the new workspace still works for this session even if
            // appsettings.json couldn't be updated — it just won't reload on next launch.
        }
    }

    private static string? FindAppSettingsPath()
    {
        var checks = new[]
        {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "Dashboard", "appsettings.json")
        };

        return checks.FirstOrDefault(File.Exists);
    }

    private static string GetWorkspaceConfigsDirectory()
    {
        var rootDir = GetRootDirectory();
        return Path.Combine(rootDir, "Dashboard", "WorkspaceConfigs").Replace('\\', '/');
    }

    // --- Delete Workspace ---
    // Only removes the workspace from appsettings.json's Workspaces list (so it stops
    // loading on future launches) and from the live tab bar right now. The
    // WorkspaceConfigs/<Name>.json file itself is deliberately left on disk — Charlie
    // may want a "restore workspace" feature later, and this keeps that possible.

    public void RemoveWorkspace(WorkspaceViewModel workspace)
    {
        if (workspace == null || !Workspaces.Contains(workspace)) return;

        var index = Workspaces.IndexOf(workspace);
        Workspaces.Remove(workspace);

        if (SelectedWorkspace == workspace)
        {
            SelectedWorkspace = Workspaces.Count > 0
                ? Workspaces[Math.Min(index, Workspaces.Count - 1)]
                : null;
        }

        RemoveWorkspaceFromAppSettings(workspace.WorkspaceTitle);

        workspace.Dispose();
    }

    private static void RemoveWorkspaceFromAppSettings(string workspaceName)
    {
        try
        {
            var path = FindAppSettingsPath();
            if (path == null) return;

            var json = File.ReadAllText(path);
            var node = JsonNode.Parse(json);
            if (node == null) return;

            if (node["Workspaces"] is not JsonArray workspacesNode) return;

            for (var i = workspacesNode.Count - 1; i >= 0; i--)
            {
                var name = workspacesNode[i]?["Name"]?.GetValue<string>();
                if (!string.IsNullOrWhiteSpace(name) && name.Equals(workspaceName, StringComparison.OrdinalIgnoreCase))
                {
                    workspacesNode.RemoveAt(i);
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, node.ToJsonString(options));
        }
        catch
        {
            // Best-effort: the tab still disappears for this session even if
            // appsettings.json couldn't be updated — worst case it reappears on next launch.
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? prop = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

    public void Dispose()
    {
        _bootCts?.Cancel();
        _bootCts?.Dispose();
        _bootCts = null;

        foreach (var ws in Workspaces)
        {
            ws.Dispose();
        }
        Workspaces.Clear();
    }

}