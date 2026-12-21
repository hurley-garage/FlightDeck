using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dashboard.Models;
using Dashboard.Models.Backchannel;

namespace Dashboard.Engines;

public sealed class AgentResponseProtocolHandler
{
    private readonly Action<AttachmentItem> _attachFile;
    private readonly Func<Task> _sendNextTurn;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AgentResponseProtocolHandler(Action<AttachmentItem> attachFile, Func<Task> sendNextTurn)
    {
        _attachFile = attachFile ?? throw new ArgumentNullException(nameof(attachFile));
        _sendNextTurn = sendNextTurn ?? throw new ArgumentNullException(nameof(sendNextTurn));
    }

    public async Task ProcessResponseAsync(string response, bool waitForFollowUp = false)
    {
        if (string.IsNullOrWhiteSpace(response)) return;

        var embeddedCmd = TryParseCommandBlock(response, "Agent");

        if (embeddedCmd != null)
        {
            if (waitForFollowUp)
            {
                await _sendNextTurn();
            }
            else
            {
                _ = System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    await _sendNextTurn();
                });
            }
        }
    }

    internal static BackchannelCommand? ParseEmbeddedCommand(string rawText, string senderName, bool suppressMarkerRecoveryNudge = false)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return null;

        var commandFromBlock = TryParseCommandBlock(rawText, senderName, suppressMarkerRecoveryNudge);
        if (commandFromBlock != null)
            return commandFromBlock;

        var passMatch = Regex.Match(rawText, @"\[PASS:\s*([A-Za-z0-9_-]+)\]", RegexOptions.IgnoreCase);
        if (passMatch.Success)
        {
            var targetAgent = passMatch.Groups[1].Value.Trim();
            return new BackchannelCommand
            {
                Command = "chat_request",
                RouteTo = targetAgent,
                From = senderName,
                Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
                {
                    message = rawText
                })).RootElement
            };
        }

        return null;
    }

    internal static bool HasActionablePayload(BackchannelCommand cmd)
    {
        if (cmd.Attachments is { Count: > 0 })
            return true;

        if (!cmd.Payload.HasValue || cmd.Payload.Value.ValueKind != JsonValueKind.Object)
            return false;

        var p = cmd.Payload.Value;
        return HasText(p, "message") || HasText(p, "prompt") || HasItems(p, "paths") || HasItems(p, "attachments");

        static bool HasText(JsonElement obj, string name) =>
            obj.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(el.GetString());

        static bool HasItems(JsonElement obj, string name) =>
            obj.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.Array && el.GetArrayLength() > 0;
    }

    internal static BackchannelCommand BuildEmptyPayloadNudge(string senderName, string? correlationId) => new()
    {
        Command = "chat_request",
        From = senderName,
        RouteTo = string.Empty,
        CorrelationId = string.IsNullOrWhiteSpace(correlationId) ? Guid.NewGuid().ToString("N") : correlationId,
        Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
        {
            message = "Empty payload detected on your last [COMMAND] block. Resend a single valid [COMMAND] with a non-empty payload."
        })).RootElement
    };

    private static BackchannelCommand? TryParseCommandBlock(string rawText, string senderName, bool suppressMarkerRecoveryNudge = false)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return null;

        var appendToMatches = Regex.Matches(rawText, @"^\[APPEND_TO\]:[ \t]*(.+?)[ \t]*$", RegexOptions.IgnoreCase | RegexOptions.Multiline);
        if (appendToMatches.Count > 0)
        {
            var appendToMatch = appendToMatches[0];
            var appendPath = appendToMatch.Groups[1].Value.Trim().Trim('"');
            var contentStart = appendToMatch.Index + appendToMatch.Length;

            Match? nextMarkerMatch = null;
            foreach (Match candidate in Regex.Matches(rawText[contentStart..], @"\[APPEND_TO\]:|\[REQUEST_FILE\]:|\[/APPEND_TO\]|\[COMMAND\]", RegexOptions.IgnoreCase))
            {
                if (!candidate.Value.Equals("[COMMAND]", StringComparison.OrdinalIgnoreCase))
                {
                    nextMarkerMatch = candidate;
                    break;
                }

                var afterTag = rawText[(contentStart + candidate.Index + candidate.Length)..].TrimStart();
                if (afterTag.StartsWith("{"))
                {
                    nextMarkerMatch = candidate;
                    break;
                }
            }
            var contentEnd = nextMarkerMatch != null ? contentStart + nextMarkerMatch.Index : rawText.Length;
            var appendContent = rawText[contentStart..contentEnd].Trim('\r', '\n');

            if (nextMarkerMatch != null && rawText[contentEnd..].TrimStart().StartsWith("[COMMAND]", StringComparison.OrdinalIgnoreCase))
            {
                appendContent = Regex.Replace(appendContent, @"\r?\n[ \t]*```[ \t]*$", string.Empty);
            }

            if (!string.IsNullOrWhiteSpace(appendPath) && !string.IsNullOrWhiteSpace(appendContent))
            {
                string? followUpCommandJson = null;
                if (nextMarkerMatch != null && rawText[contentEnd..].TrimStart().StartsWith("[COMMAND]", StringComparison.OrdinalIgnoreCase))
                {
                    var trailingMatch = Regex.Match(rawText[contentEnd..], @"\[COMMAND\]([\s\S]*?)\[\/COMMAND\]", RegexOptions.IgnoreCase);
                    if (trailingMatch.Success)
                    {
                        followUpCommandJson = trailingMatch.Groups[1].Value.Trim();
                    }
                }

                return new BackchannelCommand
                {
                    Command = "append_file",
                    From = senderName,
                    CorrelationId = Guid.NewGuid().ToString("N"),
                    Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
                    {
                        path = appendPath,
                        content = appendContent,
                        followUpCommand = followUpCommandJson
                    })).RootElement
                };
            }
        }

        string blockContent = rawText.Trim();
        var foundRecognizedCommandBlock = false;
        var hadAnyCommandSpan = false;
        var openTagMatches = Regex.Matches(rawText, @"\[COMMAND\]", RegexOptions.IgnoreCase);
        for (int i = openTagMatches.Count - 1; i >= 0; i--)
        {
            var openTag = openTagMatches[i];
            var searchFrom = openTag.Index + openTag.Length;
            var closeMatch = Regex.Match(rawText[searchFrom..], @"\[\/COMMAND\]", RegexOptions.IgnoreCase);
            if (!closeMatch.Success) continue;

            hadAnyCommandSpan = true;
            var candidate = rawText[searchFrom..(searchFrom + closeMatch.Index)].Trim();
            try
            {
                var candidateCmd = JsonSerializer.Deserialize<BackchannelCommand>(candidate, JsonOptions);
                if (candidateCmd != null &&
                    !string.IsNullOrWhiteSpace(candidateCmd.Command) &&
                    (!candidateCmd.Command.Equals("chat_request", StringComparison.OrdinalIgnoreCase) ||
                     HasActionablePayload(candidateCmd)))
                {
                    blockContent = candidate;
                    foundRecognizedCommandBlock = true;
                    break;
                }
            }
            catch (JsonException)
            {
            }
        }

        var hasUnrecognizedCommandBlock = hadAnyCommandSpan && !foundRecognizedCommandBlock;

        BackchannelCommand? cmd = null;
        try
        {
            cmd = JsonSerializer.Deserialize<BackchannelCommand>(blockContent, JsonOptions);
            if (hasUnrecognizedCommandBlock)
            {
                if (cmd == null || string.IsNullOrWhiteSpace(cmd.Command) ||
                    (cmd.Command.Equals("chat_request", StringComparison.OrdinalIgnoreCase) && !HasActionablePayload(cmd)))
                {
                    cmd = null;
                }
            }
        }
        catch (JsonException)
        {
        }

        if (cmd == null)
        {
            cmd = new BackchannelCommand
            {
                Command = "chat_request",
                From = senderName
            };

            var hasAnyMarker = Regex.IsMatch(rawText, @"\[APPEND_TO\]:|\[REQUEST_FILE\]:|\[COMMAND\]", RegexOptions.IgnoreCase);
            if (hasUnrecognizedCommandBlock)
            {
                cmd.Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
                {
                    message = "Your [COMMAND]{...}[/COMMAND] block didn't include a recognized 'command' field or actionable payload, so nothing was executed. Use the real schema, e.g. {\"command\": \"chat_request\", \"routeto\": \"...\", \"payload\": {\"message\": \"...\"}} - resend with a valid command."
                })).RootElement;
            }
            else if (!suppressMarkerRecoveryNudge && !hasAnyMarker && rawText.Trim().Length > 500)
            {
                cmd.Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
                {
                    message = "Your last reply looked like real content, but it didn't start with a recognized action marker (`[APPEND_TO]: \"<filename>\"`, `[REQUEST_FILE]: \"<path>\"`, or a `[COMMAND]{...}[/COMMAND]` block), so nothing was saved and nothing was sent anywhere. If you meant to save that content, resend it now with the correct marker as the very first line, followed by the content again."
                })).RootElement;
            }
        }
        else if (string.IsNullOrWhiteSpace(cmd.From))
        {
            cmd.From = senderName;
        }

        if (string.IsNullOrWhiteSpace(cmd.CorrelationId))
        {
            cmd.CorrelationId = Guid.NewGuid().ToString("N");
        }

        var lines = blockContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var requestedFilePaths = new List<string>();
        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();

            if (TryExtractFilepath(trimmedLine, out var filePath) && File.Exists(filePath))
            {
                cmd.Attachments ??= new List<AttachmentItem>();
                if (!cmd.Attachments.Any(a => string.Equals(a.FilePath, filePath, StringComparison.OrdinalIgnoreCase)))
                {
                    cmd.Attachments.Add(AttachmentItem.FromFile(filePath));
                }
            }

            var colonIndex = line.IndexOf(':');
            if (colonIndex <= 0) continue;

            var key = line[..colonIndex].Trim().ToUpperInvariant();
            var val = line[(colonIndex + 1)..].Trim();

            switch (key)
            {
                case "TO":
                case "ROUTETO":
                case "TARGET":
                case "PASS":
                    cmd.RouteTo = val;
                    break;

                case "[REQUEST_FILE]":
                    cmd.Command = "load_artifact";
                    requestedFilePaths.Add(val.Trim('"'));
                    break;

                case "[BOARD]":
                case "[COMMAND]":
                case "[PASS":
                case "ACTION":
                case "MESSAGE":
                    break;
                case "CORRELATIONID":
                case "CORRELATION_ID":
                    cmd.CorrelationId = val;
                    break;
            }
        }

        if (requestedFilePaths.Count > 0 && cmd.Payload == null)
        {
            cmd.Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
            {
                paths = requestedFilePaths
            })).RootElement;
        }

        if (string.IsNullOrWhiteSpace(cmd.Command))
        {
            cmd.Command = "chat_request";
        }

        return cmd;
    }

    internal static List<AttachmentItem> ParseFileAttachments(string response)
    {
        var attachments = new List<AttachmentItem>();
        if (string.IsNullOrWhiteSpace(response)) return attachments;

        var lines = response.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line)) continue;

            if (line.StartsWith("[REQUEST_FILE]:", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("[BOARD]", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("[COMMAND]", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("[PASS:", StringComparison.OrdinalIgnoreCase))
            {
                if (TryExtractFilepath(line, out var filePath) && File.Exists(filePath))
                {
                    attachments.Add(AttachmentItem.FromFile(filePath));
                }
            }
        }
        return attachments;
    }

    private static bool TryExtractFilepath(string line, out string filePath)
    {
        filePath = string.Empty;
        var firstQuote = line.IndexOf('"');
        var lastQuote = line.LastIndexOf('"');

        if (firstQuote >= 0 && lastQuote > firstQuote)
        {
            filePath = line.Substring(firstQuote + 1, lastQuote - firstQuote - 1).Trim();
            return !string.IsNullOrEmpty(filePath);
        }

        var colonIndex = line.IndexOf(':');
        if (colonIndex >= 0 && line.Length > colonIndex + 1)
        {
            filePath = line[(colonIndex + 1)..].Trim().Trim('"');
            return !string.IsNullOrEmpty(filePath);
        }

        return false;
    }
}
