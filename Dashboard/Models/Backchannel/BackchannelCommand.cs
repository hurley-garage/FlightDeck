using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Dashboard.Engines;
using Dashboard.Models;

namespace Dashboard.Models.Backchannel;

public sealed class BackchannelCommand
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [JsonPropertyName("messageId")]
    public string MessageId { get; set; } = Guid.NewGuid().ToString("N");

    [JsonPropertyName("correlationId")]
    public string? CorrelationId { get; set; }

    [JsonPropertyName("command")]
    public string Command { get; set; } = string.Empty;

    [JsonPropertyName("from")]
    public string? From { get; set; }

    /// <summary>
    /// Target selector: agent name, designation, focus, or "all".
    /// If null, runs locally on the receiving agent.
    /// </summary>
    [JsonPropertyName("routeto")]
    public object? RouteTo { get; set; }

    [JsonPropertyName("tag")]
    public string? Tag { get; set; }

    [JsonPropertyName("jobSheet")]
    public string? JobSheet { get; set; }

    [JsonPropertyName("payload")]
    public JsonElement? Payload { get; set; }

    [JsonIgnore]
    public List<AttachmentItem> Attachments { get; set; } = new();

    /// <summary>
    /// Parses either a single JSON command object or a root array batch.
    /// </summary>
    public static List<BackchannelCommand> Parse(string json, IEnumerable<AttachmentItem>? attachments = null)
    {
        var list = new List<BackchannelCommand>();
        if (string.IsNullOrWhiteSpace(json)) return list;

        JsonDocument doc;

        try
        {
            doc = JsonDocument.Parse(json);
        }
        catch
        {
            var extractedAttachments = AgentResponseProtocolHandler.ParseFileAttachments(json);
            var combinedAttachments = (attachments?.ToList() ?? new List<AttachmentItem>()).Concat(extractedAttachments).ToList();
            
            var embeddedCmd = AgentResponseProtocolHandler.ParseEmbeddedCommand(json, "Agent");
            if (embeddedCmd != null)
            {
                embeddedCmd.Attachments.AddRange(combinedAttachments);
                list.Add(embeddedCmd);
            }
            return list;
        }

        var attachList = attachments?.ToList() ?? new List<AttachmentItem>();
        var fileAttachments = AgentResponseProtocolHandler.ParseFileAttachments(json);
        attachList.AddRange(fileAttachments);

        if (doc.RootElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var elem in doc.RootElement.EnumerateArray())
            {
                var cmd = JsonSerializer.Deserialize<BackchannelCommand>(elem.GetRawText(), JsonOptions);
                if (cmd != null)
                {
                    cmd.Attachments.AddRange(attachList);
                    list.Add(cmd);
                }
            }
        }
        else if (doc.RootElement.ValueKind == JsonValueKind.Object)
        {
            var cmd = JsonSerializer.Deserialize<BackchannelCommand>(doc.RootElement.GetRawText(), JsonOptions);
            if (cmd != null)
            {
                cmd.Attachments.AddRange(attachList);
                list.Add(cmd);
            }
        }

        return list;
    }
}