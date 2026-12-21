namespace Dashboard.Models.Settings;

public class AiStudioAIServiceSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string SelectedModel { get; set; } = "gemini-3.5-flash";
    public List<string> Models { get; set; } = new();
}
