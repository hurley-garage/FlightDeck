namespace Dashboard.Models.Settings;

public class EnterpriseAIServiceSettings()
{
    public const string DefaultEndpoint = "https://aiplatform.googleapis.com/v1";

    public string Endpoint { get; set; } = DefaultEndpoint;
    public string ApiKey { get; set; } = string.Empty;
    public string SelectedModel { get; set; } = "gemini-2.5-pro";
    public List<string> Models { get; set; } = new()
    {
        "gemini-2.5-pro",
        "gemini-2.5-flash",
        "gemini-2.0-flash"
    };
}
