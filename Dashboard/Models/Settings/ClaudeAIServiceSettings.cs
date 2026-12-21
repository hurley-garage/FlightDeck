namespace Dashboard.Models.Settings;

public class ClaudeAIServiceSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string SelectedModel { get; set; } = "claude-sonnet-5";
    public List<string> Models { get; set; } = new();
}