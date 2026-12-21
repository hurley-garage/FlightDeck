namespace Dashboard.Models.Settings;

public sealed class WorkspaceConfig
{
    public string Name { get; set; } = "Default";
    public List<string> AgentNames { get; set; } = new();
}