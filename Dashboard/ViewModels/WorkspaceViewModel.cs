using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Dashboard.Engines;
using Dashboard.Models.Settings;

namespace Dashboard.ViewModels;

public sealed class WorkspaceViewModel : INotifyPropertyChanged, IDisposable
{
    private AgentViewModel? _selectedAgent;
    private readonly WorkspaceConfig _config;

    public string WorkspaceTitle { get; }
    public ObservableCollection<AgentViewModel> Agents { get; } = new();

    public AgentViewModel? SelectedAgent
    {
        get => _selectedAgent;
        set
        {
            if (_selectedAgent != value)
            {
                _selectedAgent = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsPaused
    {
        get => _config.IsPaused;
        set
        {
            if (_config.IsPaused != value)
            {
                _config.IsPaused = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PauseButtonLabel));
                PersistWorkspacePausedState();

                if (!value)
                {
                    foreach (var agent in Agents)
                    {
                        if (!agent.IsPaused)
                        {
                            _ = agent.BootAgent();
                        }
                    }
                }
            }
        }
    }

    public string PauseButtonLabel => IsPaused ? "Paused" : "Active";
   
    public event PropertyChangedEventHandler? PropertyChanged;

    public WorkspaceViewModel(WorkspaceConfig config)
    {
        _config = config;
        WorkspaceTitle = config.Name;
        LoadAgents(config.AgentNames);
        WireBackchannelPeers();
    }

    private void LoadAgents(List<string> agentNames)
    {
        // An empty AgentNames list means the workspace genuinely has no agents yet —
        // e.g. a freshly created workspace from "+ New Workspace", where agents are
        // deliberately cleared. This used to fall back to auto-loading every *.json in
        // AgentConfigs, which made a brand-new empty workspace show every agent in the
        // system instead of none. That fallback is removed; empty now just means empty.
        if (agentNames == null || agentNames.Count == 0)
        {
            return;
        }

        var agentConfigsDir = AgentEngine.GetAgentConfigsDirectory();

        foreach (var agentName in agentNames)
        {
            var targetPath = Path.Combine(agentConfigsDir, $"{agentName}.json").Replace('\\', '/');
            if (File.Exists(targetPath))
            {
                TryAddAgent(agentName, targetPath);
            }
        }

        SelectedAgent = Agents.FirstOrDefault();
    }

    private void TryAddAgent(string agentName, string configPath)
    {
        try
        {
            var engine = AgentEngine.FromConfigFile(agentName, configPath);
            var vm = new AgentViewModel(engine);
            Agents.Add(vm);
        }
        catch
        {
            // Skip unreadable agent configs
        }
    }

    // --- Role mapping (temporary team assignment) ---
    // Lets a job/lesson/handoff workflow (e.g. TicTacToe) use permanent, content-level
    // role labels like "Game Host", "Player X", "Player O" as routeto targets, instead
    // of literal agent names baked into every job/lesson/handoff file. The ONLY thing
    // that ever needs to change to hand the workflow to a different team is this one
    // small mapping file (Jobs/TicTacToe_Roles.json) — nothing in AgentConfigs, and
    // nothing in the job/lesson/handoff content itself, ever needs editing again.
    // Checked first (case-insensitively) in WireBackchannelPeers below; if the file is
    // missing, unreadable, or has no entry for the selector, resolution falls straight
    // through to the existing AgentName/Designation/Focus match unchanged — so this is
    // a no-op for every other workflow that doesn't use this file.
    private const string RoleMappingRelativePath = "Jobs/RoleMapping.json";

    private Dictionary<string, string>? TryLoadRoleMapping()
    {
        try
        {
            var rootDir = AgentEngine.GetRootDirectory();
            var mappingPath = Path.Combine(rootDir, RoleMappingRelativePath).Replace('\\', '/');
            if (!File.Exists(mappingPath)) return null;

            var json = File.ReadAllText(mappingPath);
            var raw = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            return raw != null ? new Dictionary<string, string>(raw, StringComparer.OrdinalIgnoreCase) : null;
        }
        catch
        {
            // Best-effort: a missing or malformed mapping file just falls through to
            // the normal AgentName/Designation/Focus resolution below.
            return null;
        }
    }

    private void WireBackchannelPeers()
    {
        foreach (var agent in Agents)
        {
            agent.PeerResolver = (selector, sender) =>
            {
                if (string.IsNullOrWhiteSpace(selector))
                    return Enumerable.Empty<AgentViewModel>();

                var t = selector.Trim();

                if (t.Equals("all", StringComparison.OrdinalIgnoreCase) ||
                    t.Equals("broadcast", StringComparison.OrdinalIgnoreCase))
                {
                    return Agents;
                }

                // Role mapping (e.g. "Game Host" -> "Scotty2"), checked first. See the
                // comment on TryLoadRoleMapping above.
                var roleMap = TryLoadRoleMapping();
                if (roleMap != null && roleMap.TryGetValue(t, out var mappedAgentName))
                {
                    var roleMatch = Agents.FirstOrDefault(a =>
                        a.AgentName.Equals(mappedAgentName, StringComparison.OrdinalIgnoreCase));
                    if (roleMatch != null)
                        return new[] { roleMatch };
                }

                // Match by exact AgentName, Role/Designation, or Focus within this Workspace
                var match = Agents.FirstOrDefault(a =>
                    a.AgentName.Equals(t, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(a.Settings.Agent?.Designation) &&
                     a.Settings.Agent.Designation.Equals(t, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(a.Settings.Agent?.Focus) &&
                     a.Settings.Agent.Focus.Equals(t, StringComparison.OrdinalIgnoreCase)));

                return match != null ? new[] { match } : Enumerable.Empty<AgentViewModel>();
            };
        }
    }

    public void AddAgent(AgentViewModel agentVm)
    {
        if (agentVm == null || Agents.Contains(agentVm)) return;

        Agents.Add(agentVm);
        WireBackchannelPeers();
        SelectedAgent ??= agentVm;
    }

    // --- Add Agent ---
    // Replacement for the old AgentTemplatePath/AgentTemplate.json idea (see
    // AppSettings.AgentTemplatePath — that wiring is legacy/unused now, tracked as
    // tech debt to deprecate in Fix_Backlog.md). Mirrors "+ New Workspace" exactly:
    // a required unique name, plus a "copy from" pick defaulted to DefaultAgent (our
    // system template) but able to copy any other existing agent's config instead.
    // Only Agent.Name is overridden on the copy; everything else (provider settings,
    // model lists, etc.) comes straight from whichever config was picked to copy from.
    // Agent names are global (all agent config files share one AgentConfigs folder),
    // so uniqueness is checked against every *.json in that folder, not just this
    // workspace's agents — see GetExistingAgentConfigNames().

    private const string DefaultAgentTemplateName = "DefaultAgent";

    public static List<string> GetExistingAgentConfigNames()
    {
        var dir = AgentEngine.GetAgentConfigsDirectory();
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

        return names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public AgentViewModel AddNewAgent(string newAgentName, string? copyFromName = null)
    {
        if (string.IsNullOrWhiteSpace(newAgentName))
            throw new ArgumentException("Agent name is required.", nameof(newAgentName));

        newAgentName = newAgentName.Trim();
        copyFromName = string.IsNullOrWhiteSpace(copyFromName) ? DefaultAgentTemplateName : copyFromName.Trim();

        var agentConfigsDir = AgentEngine.GetAgentConfigsDirectory();
        Directory.CreateDirectory(agentConfigsDir);

        var templatePath = Path.Combine(agentConfigsDir, $"{copyFromName}.json").Replace('\\', '/');
        var newFilePath = Path.Combine(agentConfigsDir, $"{newAgentName}.json").Replace('\\', '/');

        AgentSettings? settings = null;
        if (File.Exists(templatePath))
        {
            try
            {
                var templateJson = File.ReadAllText(templatePath);
                settings = JsonSerializer.Deserialize<AgentSettings>(templateJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                // Fall back to a blank settings object if the template is corrupted
            }
        }
        settings ??= new AgentSettings();

        settings.Agent ??= new AgentIdentityConfig();
        settings.Agent.Name = newAgentName;

        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(newFilePath, json);

        var engine = AgentEngine.FromConfigFile(newAgentName, newFilePath);
        var vm = new AgentViewModel(engine);

        AddAgent(vm);
        // AddAgent only selects if nothing was already selected — Charlie asked that
        // adding an agent always picks it, so select it explicitly here too.
        SelectedAgent = vm;

        PersistAgentNameToWorkspaceConfig(newAgentName);

        // Boot it immediately, same as every other agent gets booted on startup.
        if (!IsPaused && !vm.IsPaused)
        {
            _ = vm.BootAgent();
        }

        return vm;
    }

    private void PersistWorkspacePausedState()
    {
        try
        {
            var rootDir = AgentEngine.GetRootDirectory();
            var workspaceConfigsDir = Path.Combine(rootDir, "Dashboard", "WorkspaceConfigs").Replace('\\', '/');
            Directory.CreateDirectory(workspaceConfigsDir);
            var wsFilePath = Path.Combine(workspaceConfigsDir, $"{WorkspaceTitle}.json").Replace('\\', '/');
            var outJson = JsonSerializer.Serialize(_config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(wsFilePath, outJson);
        }
        catch
        {
            // Best-effort: toggle still applies for this session
        }
    }

    private void PersistAgentNameToWorkspaceConfig(string agentName)
    {
        try
        {
            var rootDir = AgentEngine.GetRootDirectory();
            var workspaceConfigsDir = Path.Combine(rootDir, "Dashboard", "WorkspaceConfigs").Replace('\\', '/');
            Directory.CreateDirectory(workspaceConfigsDir);

            var wsFilePath = Path.Combine(workspaceConfigsDir, $"{WorkspaceTitle}.json").Replace('\\', '/');

            WorkspaceConfig? config = null;
            if (File.Exists(wsFilePath))
            {
                try
                {
                    var wsJson = File.ReadAllText(wsFilePath);
                    config = JsonSerializer.Deserialize<WorkspaceConfig>(wsJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                catch
                {
                    // Fall back to a fresh config below if the file is corrupted
                }
            }
            config ??= new WorkspaceConfig { Name = WorkspaceTitle };
            config.AgentNames ??= new List<string>();

            if (!config.AgentNames.Any(n => n.Equals(agentName, StringComparison.OrdinalIgnoreCase)))
            {
                config.AgentNames.Add(agentName);
            }

            var outJson = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(wsFilePath, outJson);
        }
        catch
        {
            // Best-effort: the agent still works for this session even if the
            // workspace config file couldn't be updated — it just won't reload on
            // next launch.
        }
    }

    // --- Delete Agent ---
    // Same pattern as Delete Workspace: only removes the agent from this workspace's
    // WorkspaceConfigs/<Title>.json AgentNames list (so it stops loading into this
    // workspace on future launches) and from the live tab strip right now. The
    // AgentConfigs/<Name>.json file itself is deliberately left on disk — Charlie may
    // want it back later, or referenced from another workspace.

    public void RemoveAgent(AgentViewModel agentVm)
    {
        if (agentVm == null || !Agents.Contains(agentVm)) return;

        var index = Agents.IndexOf(agentVm);
        Agents.Remove(agentVm);

        if (SelectedAgent == agentVm)
        {
            SelectedAgent = Agents.Count > 0
                ? Agents[Math.Min(index, Agents.Count - 1)]
                : null;
        }

        WireBackchannelPeers();

        RemoveAgentFromWorkspaceConfig(agentVm.ConfigFileName);

        agentVm.Dispose();
    }

    private void RemoveAgentFromWorkspaceConfig(string agentConfigName)
    {
        try
        {
            var rootDir = AgentEngine.GetRootDirectory();
            var workspaceConfigsDir = Path.Combine(rootDir, "Dashboard", "WorkspaceConfigs").Replace('\\', '/');
            var wsFilePath = Path.Combine(workspaceConfigsDir, $"{WorkspaceTitle}.json").Replace('\\', '/');

            if (!File.Exists(wsFilePath)) return;

            var wsJson = File.ReadAllText(wsFilePath);
            var config = JsonSerializer.Deserialize<WorkspaceConfig>(wsJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            if (config?.AgentNames == null) return;

            config.AgentNames.RemoveAll(n => n.Equals(agentConfigName, StringComparison.OrdinalIgnoreCase));

            var outJson = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(wsFilePath, outJson);
        }
        catch
        {
            // Best-effort: the tab still disappears for this session even if the
            // workspace config file couldn't be updated — worst case it reappears
            // on next launch.
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? prop = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

    public void Dispose()
    {
        foreach (var agent in Agents)
        {
            agent.Dispose();
        }
        Agents.Clear();
    }
}
