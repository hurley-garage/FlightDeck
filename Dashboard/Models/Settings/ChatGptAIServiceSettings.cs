namespace Dashboard.Models.Settings;

public class ChatGptAIServiceSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string SelectedModel { get; set; } = "gpt-5.6-luna";
    public List<string> Models { get; set; } = new();
}
