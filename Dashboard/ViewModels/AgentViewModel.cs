using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using Dashboard.Engines;
using Dashboard.Models;
using Dashboard.Models.Backchannel;
using Dashboard.Models.Settings;
using Dashboard.Services.AIServices.Gemini;

namespace Dashboard.ViewModels;

public sealed class AgentViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly AgentEngine _agentEngine;
    private readonly AgentBackchannelQueue _backchannelQueue;
    private readonly AgentResponseProtocolHandler _protocolHandler;
    private readonly AgentBackchannelCommandHandler _commandHandler;

    private bool _isBusy;
    private bool _isBackchannelBusy;
    private bool _isBackchannelExpanded;
    private string? _errorMessage;
    private string? _statusText;
    private string _selectedModel = string.Empty;
    private CancellationTokenSource? _cts;

    public Func<string, string?, IEnumerable<AgentViewModel>>? PeerResolver { get; set; }

    public string AgentName => _agentEngine.Settings.Agent?.Name ?? _agentEngine.Name;

    // The name this agent's config file is saved under (Dashboard/AgentConfigs/<ConfigFileName>.json)
    // and the exact string a WorkspaceConfig's AgentNames list uses to reference it. Not always the
    // same as the displayed AgentName above, which can be overridden separately via Settings.Agent.Name —
    // needed for Delete Agent to remove the right entry from the workspace config.
    public string ConfigFileName => _agentEngine.Name;

    public string ActiveProvider => _agentEngine.Service != null 
        ? $"Agent ({_agentEngine.Service.ProviderName})"
        : $"Agent ({_agentEngine.Settings.ActiveAIServiceProvider ?? "Disconnected"})";

    public ObservableCollection<ChatMessage> Messages { get; } = new();
    public ObservableCollection<ChatMessage> BackchannelMessages { get; } = new();
    public ObservableCollection<string> AvailableModels { get; } = new();
    public ObservableCollection<AttachmentItem> PendingAttachments { get; } = new();
    public ObservableCollection<AttachmentItem> PendingBackchannelAttachments { get; } = new();

    public AgentSettings Settings => _agentEngine.Settings;

    public bool IsBackchannelExpanded
    {
        get => _isBackchannelExpanded;
        set
        {
            if (_isBackchannelExpanded != value)
            {
                _isBackchannelExpanded = value;
                OnPropertyChanged();
            }
        }
    }

    public string? ActiveDirectory
    {
        get => _agentEngine.Settings.Agent?.ActiveDirectory ?? "Brain/Experiments";
        set
        {
            if (_agentEngine.Settings.Agent != null && _agentEngine.Settings.Agent.ActiveDirectory != value)
            {
                _agentEngine.Settings.Agent.ActiveDirectory = value;
                OnPropertyChanged();
            }
        }
    }

    public string SelectedModel
    {
        get => _selectedModel;
        set
        {
            if (_selectedModel != value && !string.IsNullOrEmpty(value))
            {
                _selectedModel = value;
                OnPropertyChanged();
                SetModelOnActiveSettings(value);
                if (_agentEngine.Service is BaseGeminiAIService geminiService)
                {
                    geminiService.SetModel(value);
                }
            }
        }
    }

    public bool IsPaused
    {
        get => _agentEngine.Settings.IsPaused;
        set
        {
            if (_agentEngine.Settings.IsPaused != value)
            {
                _agentEngine.Settings.IsPaused = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PauseButtonLabel));
                _agentEngine.SaveSettings();

                if (!value)
                {
                    _ = LoadModelsAsync();
                    _ = BootAgent();
                }
            }
        }
    }

    public string PauseButtonLabel => IsPaused ? "Paused" : "Active";

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (_isBusy != value)
            {
                _isBusy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSend));
                OnPropertyChanged(nameof(CanStop));
            }
        }
    }

    public bool IsBackchannelBusy
    {
        get => _isBackchannelBusy;
        private set
        {
            if (_isBackchannelBusy != value)
            {
                _isBackchannelBusy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSendBackchannel));
            }
        }
    }

    public bool CanSend => !IsBusy;
    public bool CanStop => IsBusy;
    public bool CanSendBackchannel => !IsBackchannelBusy;

    public string? StatusText
    {
        get => _statusText;
        set
        {
            if (_statusText != value)
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public AgentViewModel(AgentEngine agentEngine)
    {
        _agentEngine = agentEngine ?? throw new ArgumentNullException(nameof(agentEngine));

        _protocolHandler = new AgentResponseProtocolHandler(
            attachFile: AddAttachment,
            sendNextTurn: () => SendMessageAsync(string.Empty, waitForFollowUp: true)
        );

        _commandHandler = new AgentBackchannelCommandHandler(
            agentEngine: _agentEngine,
            getAgentName: () => AgentName,
            getActiveDirectory: () => ActiveDirectory,
            peerResolver: (target, sender) => PeerResolver?.Invoke(target, sender) ?? Enumerable.Empty<AgentViewModel>(),
            notifyUi: NotifyBackchannelUIAsync,
            attachFile: item => System.Windows.Application.Current.Dispatcher.Invoke(() => AddAttachment(item)),
            sendMessage: (text, wait) => System.Windows.Application.Current.Dispatcher.InvokeAsync(() => SendMessageAsync(text, wait)).Task.Unwrap()
        );

        _backchannelQueue = new AgentBackchannelQueue(_agentEngine, _commandHandler.ExecuteCommandAsync);

        SyncModelsFromSettings();
        
        if (!IsPaused)
        {
            _ = LoadModelsAsync();
        }
        
        // Auto-boot agent identity and artifact into FIFO queue
        //BootAgent();
    }

    public async Task BootAgent()
    {
        if (IsPaused) return;
        await _commandHandler.ExecuteCommandAsync(new BackchannelCommand { Command = "boot_identity", From = AgentName });
        await _commandHandler.ExecuteCommandAsync(new BackchannelCommand { Command = "load_current_artifact", From = AgentName });

        //EnqueueExternalCommand(new BackchannelCommand { Command = "boot_identity" });
        //EnqueueExternalCommand(new BackchannelCommand { Command = "load_artifact" });
    }

    public void AddAttachment(AttachmentItem item)
    {
        if (item != null)
            PendingAttachments.Add(item);
    }

    public void RemoveAttachment(AttachmentItem item)
    {
        if (item != null)
            PendingAttachments.Remove(item);
    }

    public void AddBackchannelAttachment(AttachmentItem item)
    {
        if (item != null)
            PendingBackchannelAttachments.Add(item);
    }

    public void RemoveBackchannelAttachment(AttachmentItem item)
    {
        if (item != null)
            PendingBackchannelAttachments.Remove(item);
    }

    public void RefreshFromDisk()
    {
        _agentEngine.ReloadFromDisk();
        SyncModelsFromSettings();
        OnPropertyChanged(nameof(AgentName));
        OnPropertyChanged(nameof(ActiveProvider));
        OnPropertyChanged(nameof(Settings));
        _ = LoadModelsAsync();
    }

    public void SyncModelsFromSettings()
    {
        AvailableModels.Clear();
        var s = _agentEngine.Settings;
        var provider = (s.ActiveAIServiceProvider ?? string.Empty).Trim().ToLowerInvariant();

        List<string>? configModels;
        string? activeSelected;

        switch (provider)
        {
            case "aistudio":
                configModels = s.AiStudio.Models;
                activeSelected = s.AiStudio.SelectedModel;
                break;
            case "enterprise":
            case "enterpriseai":
                configModels = s.EnterpriseAi.Models;
                activeSelected = s.EnterpriseAi.SelectedModel;
                break;
            case "chatgpt":
                configModels = s.ChatGPT.Models;
                activeSelected = s.ChatGPT.SelectedModel;
                break;
            case "claude":
                configModels = s.Claude.Models;
                activeSelected = s.Claude.SelectedModel;
                break;
            default:
                configModels = s.VertexAi.Models;
                activeSelected = s.VertexAi.SelectedModel;
                break;
        }

        if (configModels is { Count: > 0 })
        {
            foreach (var m in configModels.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!AvailableModels.Contains(m))
                    AvailableModels.Add(m);
            }
        }

        _selectedModel = !string.IsNullOrWhiteSpace(activeSelected)
            ? activeSelected
            : (AvailableModels.Count > 0 ? AvailableModels[0] : "gemini-2.5-flash");

        if (!AvailableModels.Contains(_selectedModel))
            AvailableModels.Insert(0, _selectedModel);

        OnPropertyChanged(nameof(AvailableModels));
        OnPropertyChanged(nameof(SelectedModel));
    }

    private void SetModelOnActiveSettings(string model)
    {
        var s = _agentEngine.Settings;
        var provider = (s.ActiveAIServiceProvider ?? string.Empty).Trim().ToLowerInvariant();
        switch (provider)
        {
            case "aistudio": s.AiStudio.SelectedModel = model; break;
            case "enterprise":
            case "enterpriseai": s.EnterpriseAi.SelectedModel = model; break;
            case "chatgpt": s.ChatGPT.SelectedModel = model; break;
            case "claude": s.Claude.SelectedModel = model; break;
            default: s.VertexAi.SelectedModel = model; break;
        }
    }

    public async Task LoadModelsAsync()
    {
        if (IsPaused || _agentEngine.Service == null) return;

        try
        {
            var discoveredModels = await _agentEngine.Service.GetAvailableModelsAsync();

            if (discoveredModels is { Count: > 0 })
            {
                await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    foreach (var model in discoveredModels)
                    {
                        if (!AvailableModels.Contains(model))
                        {
                            AvailableModels.Add(model);
                        }
                    }

                    if (!AvailableModels.Contains(_selectedModel))
                    {
                        AvailableModels.Insert(0, _selectedModel);
                    }
                    OnPropertyChanged(nameof(AvailableModels));
                    OnPropertyChanged(nameof(SelectedModel));
                });
            }
        }
        catch
        {
        }
    }

    public string SaveConfiguration(bool replaceService, bool persistToFile = false)
    {
        string savedPath = string.Empty;

        if (replaceService)
        {
            _agentEngine.InitializeService();
            SyncModelsFromSettings();
        }

        if (persistToFile)
        {
            savedPath = _agentEngine.SaveSettings();
        }

        OnPropertyChanged(nameof(AgentName));
        OnPropertyChanged(nameof(ActiveProvider));
        OnPropertyChanged(nameof(SelectedModel));
        _ = LoadModelsAsync();

        return savedPath;
    }

    public async Task SendMessageAsync(string text, bool waitForFollowUp = false)
    {
        if ((string.IsNullOrWhiteSpace(text) && PendingAttachments.Count == 0) || IsBusy) return;

        IsBusy = true;
        ErrorMessage = null;
        _cts = new CancellationTokenSource();

        var attachmentsList = PendingAttachments.ToList();
        PendingAttachments.Clear();

        var agentRoleName = _agentEngine.Service != null
            ? $"Agent ({_agentEngine.Service.ProviderName})"
            : $"Agent ({_agentEngine.Settings.ActiveAIServiceProvider ?? "Disconnected"})";

        var userMsg = new ChatMessage 
        { 
            Role = "USER", 
            Text = text,
            Attachments = attachmentsList
        };

        var agentMsg = new ChatMessage 
        { 
            Role = agentRoleName, 
            Text = "", 
            IsThinking = true, 
            ThinkingStatus = "Thinking..." 
        };

        Messages.Add(userMsg);
        Messages.Add(agentMsg);

        _agentEngine.AppendChatLog("USER", text);

        var progress = new Progress<string>(update =>
        {
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                agentMsg.ThinkingStatus = update;
                StatusText = update;
            });
        });

        string? responseText = null;

        try
        {
            if (_agentEngine.Service is BaseGeminiAIService geminiService && (attachmentsList == null || attachmentsList.Count == 0))
            {
                await foreach (var chunk in geminiService.StreamMessageAsync(text, progress: progress, cancellationToken: _cts.Token))
                {
                    agentMsg.Text += chunk;
                }
            }
            else
            {
                agentMsg.Text = await _agentEngine.SendMessageAsync(text, attachmentsList, cancellationToken: _cts.Token, status: progress);
            }

            responseText = agentMsg.Text;
            _agentEngine.AppendChatLog(agentRoleName, agentMsg.Text);
        }
        catch (OperationCanceledException)
        {
            if (string.IsNullOrWhiteSpace(agentMsg.Text))
            {
                agentMsg.Text = "[Generation stopped by user]";
            }
            else
            {
                agentMsg.Text += " [Stopped]";
            }
            _agentEngine.AppendChatLog(agentRoleName, agentMsg.Text);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.ToString();
            if (string.IsNullOrWhiteSpace(agentMsg.Text))
            {
                Messages.Remove(agentMsg);
            }
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            IsBusy = false;
            StatusText = null;
            agentMsg.IsThinking = false;
        }

        // Process response outside finally so IsBusy is completely reset first
        if (!string.IsNullOrWhiteSpace(responseText))
        {
            // The reply to the boot-identity handshake prompt legitimately has no action to take,
            // but can run long enough (echoing back the injected identity variables) to false-fire
            // AgentResponseProtocolHandler's "forgot the marker" recovery nudge - confirmed
            // 2026-09-12 with Spock. Recognizing it here, from the outbound prompt we ourselves
            // just sent, is a structural signal rather than a guess at the LLM's reply content.
            var isBootAckTurn = text.StartsWith(AgentBackchannelCommandHandler.BootIdentityPromptMarker, StringComparison.Ordinal);

            // Parse any embedded [COMMAND] or [PASS:] blocks generated by the agent and enqueue them
            var embeddedCmd = AgentResponseProtocolHandler.ParseEmbeddedCommand(responseText, AgentName, isBootAckTurn);

           // if (embeddedCmd != null && (embeddedCmd.Attachments.Count > 0 || embeddedCmd.Payload != null))
            //{
                if (embeddedCmd != null)
                {
                    _backchannelQueue.Enqueue(embeddedCmd);
                }

                //await _protocolHandler.ProcessResponseAsync(responseText, waitForFollowUp);
            //}
        }
    }

    public async Task QueryActiveDirectoryAsync()
    {
        await SendMessageAsync("ActiveDirectory?");
        var lastReply = Messages.LastOrDefault(m => m.Role.StartsWith("Agent"))?.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(lastReply))
        {
            ActiveDirectory = lastReply.Trim('`', '"', ' ');
        }
    }

    public async Task SendBackchannelMessageAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text) && PendingBackchannelAttachments.Count == 0) return;

        IsBackchannelBusy = true;
        var attachmentsList = PendingBackchannelAttachments.ToList();
        PendingBackchannelAttachments.Clear();

        BackchannelMessages.Add(new ChatMessage
        {
            Role = "BACKCHANNEL_IN",
            Text = text,
            Attachments = attachmentsList
        });

        _agentEngine.AppendBackchannelLog("BACKCHANNEL_IN", text);

        try
        {
            var commands = BackchannelCommand.Parse(text, null); // attachmentsList);
            foreach (var cmd in commands)
            {
                if (!string.IsNullOrWhiteSpace(cmd.Command))
                {
                    if (string.IsNullOrWhiteSpace(cmd.From))
                        cmd.From = AgentName;

                    _backchannelQueue.Enqueue(cmd);
                }
            }

            foreach(var attachment in attachmentsList)
            {
                var rootDir = AgentEngine.GetRootDirectory();
                var qualifiedPath = Path.Combine(rootDir, attachment.FilePath + "");
                var json = File.ReadAllText(qualifiedPath);
                var commands2 = BackchannelCommand.Parse(json, null);
                foreach (var cmd in commands2)
                {
                    if (string.IsNullOrWhiteSpace(cmd.From))
                        cmd.From = AgentName;

                    _backchannelQueue.Enqueue(cmd);
                    
                }
            }
        }
        catch (Exception ex)
        {
            _agentEngine.AppendBackchannelLog("BACKCHANNEL_PARSE_ERROR", ex.ToString());
            BackchannelMessages.Add(new ChatMessage
            {
                Role = "BACKCHANNEL_ERROR",
                Text = $"Parse error: {ex.ToString()}"
            });
        }

        await Task.CompletedTask;
        IsBackchannelBusy = false;
    }

    public void EnqueueExternalCommand(BackchannelCommand cmd)
    {
        _backchannelQueue.Enqueue(cmd);
    }

    private async Task NotifyBackchannelUIAsync(string role, string text)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            BackchannelMessages.Add(new ChatMessage
            {
                Role = role,
                Text = text
            });
        });
    }

    public void Stop()
    {
        _cts?.Cancel();
    }

    public void DismissError() => ErrorMessage = null;

    public void ClearTranscript()
    {
        Messages.Clear();
        ErrorMessage = null;
        //_agentEngine.ClearHistory();
        //_agentEngine.InitializeService();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        _backchannelQueue.Dispose();
        _agentEngine.Dispose();
    }
}