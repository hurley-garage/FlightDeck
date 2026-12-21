namespace Dashboard.Models.Settings;

public class VertexAiServiceSettings
{
    public string ProjectId { get; set; } = string.Empty;
    public string Location { get; set; } = "us-central1";
    public string SelectedModel { get; set; } = "gemini-2.5-flash";
    public List<string> Models { get; set; } = new();
}
