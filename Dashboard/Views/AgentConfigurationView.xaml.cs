using System.Windows;
using System.Windows.Controls;
using Dashboard.Models.Settings;

namespace Dashboard.Views;

public partial class AgentConfigurationView : UserControl
{
    private AgentSettings? _settings;
    private Action<AgentSettings, bool>? _settingsChanged;
    private Func<string>? _onSaveRequested;
    private bool _isSyncing;

    public AgentConfigurationView()
    {
        InitializeComponent();
    }

    public void ShowIdentityMode(bool show)
    {
        IdentityPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        ConfigPanel.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
    }

    public void Bind(AgentSettings settings, string agentName, Action<AgentSettings, bool> settingsChanged, Func<string>? onSaveRequested = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _settingsChanged = settingsChanged ?? throw new ArgumentNullException(nameof(settingsChanged));
        _onSaveRequested = onSaveRequested;
        
        _settings.Agent ??= new AgentIdentityConfig();
        if (string.IsNullOrWhiteSpace(_settings.Agent.Name))
            _settings.Agent.Name = agentName;

        LoadConfiguration();
    }

    public void LoadConfiguration()
    {
        if (_settings == null) return;
        _isSyncing = true;
        try
        {
            var s = _settings;

            s.Agent ??= new AgentIdentityConfig();
            TxtDesignation.Text = s.Agent.Designation;
            TxtAgentName.Text = s.Agent.Name;
            TxtAgentFocus.Text = s.Agent.Focus;

            var active = (s.ActiveAIServiceProvider ?? string.Empty).Trim().ToLowerInvariant();
            CmbAiServiceProvider.SelectedIndex = active switch
            {
                "aistudio" => 1,
                "enterprise" or "enterpriseai" => 2,
                "chatgpt" => 3,
                "claude" => 4,
                _ => 0
            };

            TxtVertexProject.Text = s.VertexAi.ProjectId;
            TxtVertexLocation.Text = s.VertexAi.Location;
            TxtAiStudioKey.Password = s.AiStudio.ApiKey;
            TxtEnterpriseEndpoint.Text = string.IsNullOrWhiteSpace(s.EnterpriseAi.Endpoint)
                ? EnterpriseAIServiceSettings.DefaultEndpoint
                : s.EnterpriseAi.Endpoint;
            TxtEnterpriseKey.Password = s.EnterpriseAi.ApiKey;
            TxtChatGPTKey.Password = s.ChatGPT.ApiKey;
            TxtClaudeKey.Password = s.Claude.ApiKey;

            PopulateList(CmbVertexModel, s.VertexAi.Models, s.VertexAi.SelectedModel);
            PopulateList(CmbAiStudioModel, s.AiStudio.Models, s.AiStudio.SelectedModel);
            PopulateList(CmbEnterpriseModel, s.EnterpriseAi.Models, s.EnterpriseAi.SelectedModel);
            PopulateList(CmbChatGPTModel, s.ChatGPT.Models, s.ChatGPT.SelectedModel);
            PopulateList(CmbClaudeModel, s.Claude.Models, s.Claude.SelectedModel);

            UpdatePanelVisibility();
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private static void PopulateList(ComboBox combo, List<string>? models, string? selected)
    {
        combo.Items.Clear();
        if (models != null)
        {
            foreach (var m in models.Distinct(StringComparer.OrdinalIgnoreCase))
                combo.Items.Add(m);
        }

        if (!string.IsNullOrEmpty(selected) && combo.Items.Contains(selected))
            combo.SelectedItem = selected;
        else if (combo.Items.Count > 0)
            combo.SelectedIndex = 0;
    }

    private void UpdatePanelVisibility()
    {
        VertexPanel.Visibility = CmbAiServiceProvider.SelectedIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
        AiStudioPanel.Visibility = CmbAiServiceProvider.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        EnterprisePanel.Visibility = CmbAiServiceProvider.SelectedIndex == 2 ? Visibility.Visible : Visibility.Collapsed;
        ChatGPTPanel.Visibility = CmbAiServiceProvider.SelectedIndex == 3 ? Visibility.Visible : Visibility.Collapsed;
        ClaudePanel.Visibility = CmbAiServiceProvider.SelectedIndex == 4 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Notify(bool replaceService)
    {
        if (_isSyncing || _settings == null) return;
        _settingsChanged?.Invoke(_settings, replaceService);
    }

    private void CmbAiServiceProvider_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing || _settings == null) return;

        _settings.ActiveAIServiceProvider = CmbAiServiceProvider.SelectedIndex switch
        {
            1 => "AiStudio",
            2 => "Enterprise",
            3 => "ChatGPT",
            4 => "Claude",
            _ => "VertexAi"
        };

        UpdatePanelVisibility();
        Notify(true);
    }

    private void TxtIdentity_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing || _settings == null) return;
        _settings.Agent ??= new AgentIdentityConfig();
        _settings.Agent.Designation = TxtDesignation.Text.Trim();
        _settings.Agent.Name = TxtAgentName.Text.Trim();
        _settings.Agent.Focus = TxtAgentFocus.Text.Trim();
    }

    private void IdentityField_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_settings == null) return;
        _settings.Agent ??= new AgentIdentityConfig();
        _settings.Agent.Designation = TxtDesignation.Text.Trim();
        _settings.Agent.Name = TxtAgentName.Text.Trim();
        _settings.Agent.Focus = TxtAgentFocus.Text.Trim();
        Notify(false);
    }

    private void ConfigField_LostFocus(object sender, RoutedEventArgs e)
    {
        Notify(false);
    }

    private void CmbVertexModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null && CmbVertexModel.SelectedItem is string m)
        {
            _settings.VertexAi.SelectedModel = m;
            Notify(true);
        }
    }

    private void CmbAiStudioModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null && CmbAiStudioModel.SelectedItem is string m)
        {
            _settings.AiStudio.SelectedModel = m;
            Notify(true);
        }
    }

    private void CmbEnterpriseModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null && CmbEnterpriseModel.SelectedItem is string m)
        {
            _settings.EnterpriseAi.SelectedModel = m;
            Notify(true);
        }
    }

    private void CmbChatGPTModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null && CmbChatGPTModel.SelectedItem is string m)
        {
            _settings.ChatGPT.SelectedModel = m;
            Notify(true);
        }
    }

    private void CmbClaudeModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null && CmbClaudeModel.SelectedItem is string m)
        {
            _settings.Claude.SelectedModel = m;
            Notify(true);
        }
    }

    private void TxtVertexProject_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.VertexAi.ProjectId = TxtVertexProject.Text.Trim();
    }

    private void TxtVertexLocation_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.VertexAi.Location = TxtVertexLocation.Text.Trim();
    }

    private void TxtAiStudioKey_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.AiStudio.ApiKey = TxtAiStudioKey.Password;
    }

    private void TxtEnterpriseEndpoint_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.EnterpriseAi.Endpoint = TxtEnterpriseEndpoint.Text.Trim();
    }

    private void TxtEnterpriseKey_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.EnterpriseAi.ApiKey = TxtEnterpriseKey.Password;
    }

    private void TxtChatGPTKey_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.ChatGPT.ApiKey = TxtChatGPTKey.Password;
    }

    private void TxtClaudeKey_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (!_isSyncing && _settings != null) _settings.Claude.ApiKey = TxtClaudeKey.Password;
    }

    private void BtnSaveConfig_Click(object sender, RoutedEventArgs e)
    {
        if (_settings != null)
        {
            _settings.Agent ??= new AgentIdentityConfig();
            _settings.Agent.Designation = TxtDesignation.Text.Trim();
            _settings.Agent.Name = TxtAgentName.Text.Trim();
            _settings.Agent.Focus = TxtAgentFocus.Text.Trim();
        }

        Notify(true);
        var savedPath = _onSaveRequested?.Invoke() ?? string.Empty;

        TxtSaveFeedback.Text = !string.IsNullOrWhiteSpace(savedPath)
            ? $"Saved ✓ {savedPath}"
            : "Saved ✓";
    }
}