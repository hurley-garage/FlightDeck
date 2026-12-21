using System.Text.Json.Serialization;

namespace Dashboard.Models.Settings;

public class AgentSettings
{
    public AgentIdentityConfig Agent { get; set; } = new();

    public string ActiveAIServiceProvider { get; set; } = "VertexAi";
    public string ActiveStorageProvider { get; set; } = "Local";
    public bool IsPaused { get; set; } = true;


    public VertexAiServiceSettings VertexAi { get; set; } = new();
    public EnterpriseAIServiceSettings EnterpriseAi { get; set; } = new();
    public AiStudioAIServiceSettings AiStudio { get; set; } = new();
    public ChatGptAIServiceSettings ChatGPT { get; set; } = new();
    public ClaudeAIServiceSettings Claude { get; set; } = new();

    [JsonIgnore]
    public AIProviderType SelectedProvider => (ActiveAIServiceProvider ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "aistudio" => AIProviderType.GeminiAiStudio,
        "enterprise" or "enterpriseai" => AIProviderType.GeminiEnterprise,
        "chatgpt" => AIProviderType.ChatGPT,
        "claude" => AIProviderType.Claude,
        _ => AIProviderType.GeminiVertex
    };
}

public sealed class AgentIdentityConfig
{
    public string Name { get; set; } = "Main Agent";
    public string Designation { get; set; } = "AI-1";
    public string Focus { get; set; } = "Main Agent";
    public string? CurrentArtifact { get; set; }
    public string? ActiveDirectory { get; set; } = "Brain/Experiments";
}