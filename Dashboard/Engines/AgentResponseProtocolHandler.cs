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

    private static BackchannelCommand? TryParseCommandBlock(string rawText, string senderName, bool suppressMarkerRecoveryNudge = false)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return null;

        // [APPEND_TO] marker: lets an agent append a large, natural-language reply (a review,
        // an audit, a report - anything long) straight to a file without ever having to
        // reformat or JSON-escape its own text. This is checked against the FULL raw response,
        // BEFORE any [COMMAND] block is located and narrowed to. An agent occasionally combines
        // an [APPEND_TO] and a [COMMAND] block in the same reply (against the "one action per
        // turn" protocol) - e.g. Spock appending its validation and then immediately issuing a
        // do_job route in the same message. If [COMMAND] narrowing ran first, blockContent would
        // become just the JSON inside [COMMAND]...[/COMMAND], and the [APPEND_TO] content -
        // living outside that block - would be silently discarded and never saved, even though
        // the do_job route still fired (confirmed 2026-09-09: Spock_ReviewValidator_Validation.md
        // never got written, while Spock's do_job route to Scotty succeeded and the pipeline
        // finished "successfully" with a missing file). So when both are present, the append
        // always wins for this turn; the trailing [COMMAND] is intentionally NOT processed here -
        // the append handler's continuation nudge prompts the agent to issue it on its next turn
        // instead, which also correctly restores one-action-per-turn.
        var appendToMatches = Regex.Matches(rawText, @"^\[APPEND_TO\]:[ \t]*(.+?)[ \t]*$", RegexOptions.IgnoreCase | RegexOptions.Multiline);
        if (appendToMatches.Count > 0)
        {
            var appendToMatch = appendToMatches[0];
            var appendPath = appendToMatch.Groups[1].Value.Trim().Trim('"');
            var contentStart = appendToMatch.Index + appendToMatch.Length;
            // If the agent accidentally tries to chain another action in the same reply (seen in
            // practice - the model glues a second [APPEND_TO], a [REQUEST_FILE], or a [COMMAND]
            // block directly onto the end of its previous sentence, sometimes with NO line break
            // at all), a line-anchored search for the next marker misses it entirely and the
            // whole rest of the reply - including that stray marker text and whatever content
            // follows it - gets swallowed into this append's content. So scan for the next
            // occurrence of any of these markers anywhere in the remaining text, glued to prior
            // text or not, and stop content there. Only the first, complete instance of this
            // append is ever saved.
            //
            // [APPEND_TO]: and [REQUEST_FILE]: REQUIRE their trailing colon here - without it,
            // this would false-trigger on ordinary prose that merely *mentions* the token (seen
            // in practice 2026-09-09: ChristianWolff's audit approvingly described TARS's output
            // as "adhering to the `[APPEND_TO]` guidance", no colon follows the bracket there,
            // and a colon-optional version of this regex chopped the entire rest of a complete,
            // well-formed audit off at that exact sentence). [/APPEND_TO] never carries a trailing
            // colon in real usage and is unambiguous marker syntax on its own, so it's matched
            // without requiring one.
            //
            // [COMMAND] gets its own, stricter check below rather than joining the alternation
            // above: confirmed 2026-09-12, a SECOND instance of the exact same failure shape hit a
            // different Auditor reply, which described the protocol accurately - "...the
            // `[APPEND_TO]` marker for saving content and the `[COMMAND]` marker for hand-off is
            // implicitly confirmed..." - a bare, backtick-wrapped mention with no colon and no
            // accompanying [/COMMAND] anywhere near it. A colon requirement doesn't help here (real
            // [COMMAND] tags never carry one either), so instead: scan every literal "[COMMAND]"
            // occurrence in order and only accept the first one that's actually followed by "{"
            // (allowing whitespace/newlines) - the start of its JSON payload - as the real
            // hand-off. A prose mention is followed by more words, never "{", so it's skipped and
            // the scan keeps looking rather than truncating the append there. That earlier incident
            // silently cut ChristianWolff_Auditor_Audit.md's saved content in half, with the
            // orphaned tail (including the REAL [COMMAND] block) shoved into a followUpCommand
            // string that failed to parse as JSON and quietly did nothing - the pipeline only
            // survived because the agent happened to resend a fresh command on its next turn.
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
                // Bare "[COMMAND]" mention in prose, not followed by a JSON payload - not the real
                // marker, keep scanning for the next candidate instead of stopping here.
            }
            var contentEnd = nextMarkerMatch != null ? contentStart + nextMarkerMatch.Index : rawText.Length;
            var appendContent = rawText[contentStart..contentEnd].Trim('\r', '\n');

            // If the agent wrapped its trailing [COMMAND] hand-off in a markdown code fence (seen
            // in practice - e.g. ChristianWolff's audit reply), the fence's OPENING ``` line lands
            // inside appendContent: the marker scan above stops exactly at the literal "[COMMAND]"
            // tag, right after that fence line, so it never gets excluded. Confirmed 2026-09-12:
            // ChristianWolff_Auditor_Audit.md was saved with a dangling, unmatched ``` at the very
            // end because of this. Strip one only when it's a bare fence line with nothing else on
            // it, and only when we already know a [COMMAND] block actually follows - this can never
            // eat a legitimate closing fence from real content elsewhere in the append.
            if (nextMarkerMatch != null && rawText[contentEnd..].TrimStart().StartsWith("[COMMAND]", StringComparison.OrdinalIgnoreCase))
            {
                appendContent = Regex.Replace(appendContent, @"\r?\n[ \t]*```[ \t]*$", string.Empty);
            }

            if (!string.IsNullOrWhiteSpace(appendPath) && !string.IsNullOrWhiteSpace(appendContent))
            {
                // The agent sometimes glues a [COMMAND] hand-off directly onto the end of this same
                // [APPEND_TO] reply (against the "one action per turn" protocol) - e.g. ChristianWolff
                // appending its audit and then immediately emitting do_job in the same message. The old
                // behavior discarded that trailing command entirely and relied on the append's "continue
                // to your next action" nudge to get the agent to reissue it - confirmed 2026-09-09 that
                // this is NOT reliable: the agent can see its own prior message already contains the
                // [COMMAND] block, conclude it already fired, and never resend it - silently stalling the
                // pipeline (ChristianWolff -> Scotty hand-off never arrived; no error anywhere in the
                // logs). Rather than depend on the agent noticing and retrying, parse that trailing
                // command here and carry it along so the caller can execute it right after the append
                // completes - both actions the agent clearly intended, both actually happen, without a
                // second round trip through the model.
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

        // Locate the real [COMMAND]...[/COMMAND] block. A naive "first [COMMAND] to first
        // [/COMMAND]" match (the old behavior here) breaks when earlier plain-text in the same
        // reply happens to mention the literal marker itself - confirmed 2026-09-10: a Game
        // Host's invalid-move rejection re-sends its own turn-prompt wording, which used to spell
        // out "...wrapped in a [COMMAND] hand-off... a plain-text reply with no [COMMAND] block
        // will stall the match" in plain prose, with no [APPEND_TO] involved (so the hardened
        // append-side parsing above never runs). The first "[COMMAND]" match landed on that prose
        // mention, not the real tag glued on afterward, and lazily extended to the one real
        // [/COMMAND] at the very end - capturing a garbled mix of prose and JSON that failed to
        // deserialize and silently produced an empty, unrouted command. To avoid depending on
        // every future Lesson/prose never mentioning the marker by name, scan candidate
        // [COMMAND]...[/COMMAND] spans starting from the LAST "[COMMAND]" tag backward (the real,
        // intentionally-authored block is normally the one nearest the end of the reply) and use
        // the first candidate whose content actually parses as valid JSON - a stray prose mention
        // of "[COMMAND]" is never followed by valid JSON on its own, so it's skipped automatically.
        string blockContent = rawText.Trim();
        var foundRecognizedCommandBlock = false;
        // True only for an opening [COMMAND] tag that has a matching [/COMMAND] somewhere after it
        // - i.e. a real attempted block, not just the bare word appearing in prose. Confirmed
        // 2026-09-12: TARS2 acknowledged its role with plain prose that merely mentioned "the
        // specified `[COMMAND]` block format" with no actual block anywhere in the reply, and the
        // schema-check below (hasUnrecognizedCommandBlock) used to count that bare mention as "a
        // command block was attempted and failed," wrongly telling TARS2 to resend a command it
        // never tried to issue. Tracking real spans separately keeps that check scoped to replies
        // that actually opened AND closed a block.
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
                // Confirmed 2026-09-12: System.Text.Json happily deserializes ANY well-formed JSON
                // object into a BackchannelCommand, silently ignoring properties it doesn't
                // recognize - so a well-formed but wrong-schema block (e.g. an agent replying with
                // {"action": "session_acknowledgment", "status": "ready", ...} instead of the real
                // {"command": "...", ...} vocabulary) used to parse "successfully" into an empty,
                // useless command (blank Command, no RouteTo/Payload) instead of being rejected -
                // seen when Spock recovered from a false-positive marker nudge with exactly this
                // shape and the resulting empty chat_request silently went nowhere. Require a real,
                // non-empty Command before accepting this candidate as the real block; otherwise
                // keep scanning further back, exactly as if this candidate hadn't parsed at all.
                var candidateCmd = JsonSerializer.Deserialize<BackchannelCommand>(candidate, JsonOptions);
                if (candidateCmd != null && !string.IsNullOrWhiteSpace(candidateCmd.Command))
                {
                    blockContent = candidate;
                    foundRecognizedCommandBlock = true;
                    break;
                }
            }
            catch (JsonException)
            {
                // This "[COMMAND]" mention wasn't the real block (prose, most likely) - try the
                // next one further back.
            }
        }

        // At least one real [COMMAND]...[/COMMAND] span was present in the reply, but nothing
        // inside it deserialized into a real, non-empty command (see loop above) - the reply
        // intended to issue a command and failed, which is a different, more specific failure than
        // "no marker at all" below. Deliberately keyed on hadAnyCommandSpan, not openTagMatches.Count
        // - a bare "[COMMAND]" mention in prose with no closing tag must never count here.
        var hasUnrecognizedCommandBlock = hadAnyCommandSpan && !foundRecognizedCommandBlock;

        BackchannelCommand? cmd = null;
        try
        {
            cmd = JsonSerializer.Deserialize<BackchannelCommand>(blockContent, JsonOptions);
            if (hasUnrecognizedCommandBlock)
            {
                // blockContent fell back to the untouched raw reply (no candidate above
                // qualified) - only treat this as a real command if the ENTIRE reply happens to
                // be one bare, schema-correct JSON object, not just "happened not to throw."
                if (cmd == null || string.IsNullOrWhiteSpace(cmd.Command))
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

            // Recovery nudge for a "forgot the marker entirely" reply - the third distinct way
            // this has been observed to silently kill a Book Review run (2026-09-10): TARS wrote
            // a full multi-paragraph Chapter 7 review as plain prose with no [APPEND_TO] line in
            // front of it at all. Lesson_Book_Review.md already warns this exact thing "will not
            // be saved... nothing will prompt you to try again" - true before this fix, since this
            // fallback used to silently build an empty chat_request (no RouteTo, no Payload) and
            // nothing downstream ever surfaced the failure. Symmetric with the earlier Chapter 1
            // stall, where TARS wrote "Requesting file: <path>" in prose instead of the
            // [REQUEST_FILE]: marker - same silent-death shape, different marker, same fallback.
            //
            // This must NOT fire on every unresolved reply - an earlier attempt at exactly this
            // idea (see Fix_Backlog.md, 2026-09-09) nudged on ANY chat_request with no
            // message/attachments, which also fires on completely normal, silent, non-actionable
            // replies (e.g. a boot acknowledgment: "Okay, I understand the context provided... How
            // can I assist you?", observed ~150-250 characters) and caused a real, confirmed
            // infinite loop - 7+ identical nudge/reply round trips in under 3 minutes, real API
            // spend each time, no natural end. That regression was fixed by narrowing the earlier
            // nudge to only fire when payload.paths was set (a genuine failed [REQUEST_FILE]).
            // This new check is narrowed the same way, for a different failure shape: only fire
            // when the reply contains NONE of the three recognized action markers anywhere
            // ([APPEND_TO]:, [REQUEST_FILE]:, [COMMAND]) AND is long enough that it's very
            // unlikely to be a short conversational acknowledgment or a TicTacToe player's
            // MOVE/RATIONALE reply (both observed well under 250 characters in practice) - every
            // dropped Review/Observation/Audit seen so far has run several thousand characters. A
            // 500-character floor keeps every previously-silent, non-actionable reply silent
            // exactly as before, and only nudges when the agent has clearly written substantive
            // content that never got marked for saving.
            var hasAnyMarker = Regex.IsMatch(rawText, @"\[APPEND_TO\]:|\[REQUEST_FILE\]:|\[COMMAND\]", RegexOptions.IgnoreCase);
            if (hasUnrecognizedCommandBlock)
            {
                // A [COMMAND]{...}[/COMMAND] block was present but didn't use the real vocabulary
                // (e.g. {"action": "...", "status": "..."} instead of {"command": "...", ...}) -
                // tell the agent exactly what's expected instead of silently no-op'ing, same spirit
                // as the "forgot the marker entirely" nudge below but for a different failure shape.
                cmd.Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
                {
                    message = "Your [COMMAND]{...}[/COMMAND] block didn't include a recognized 'command' field, so nothing was executed. Use the real schema, e.g. {\"command\": \"do_job\", \"routeto\": \"...\", \"jobSheet\": \"...\", \"tag\": \"...\"} (or \"chat_request\", \"append_file\", \"stage_artifact\", etc. in place of \"do_job\") - resend with a valid command."
                })).RootElement;
            }
            else if (!suppressMarkerRecoveryNudge && !hasAnyMarker && rawText.Trim().Length > 500)
            {
                // suppressMarkerRecoveryNudge is set only for the direct reply to a boot_identity
                // handshake (see AgentViewModel.SendMessageAsync) - confirmed 2026-09-12: this
                // exact nudge false-fired on Spock's boot ack, which legitimately has no action to
                // take but ran past 500 characters purely by restating the injected identity
                // variables back in a bulleted list. Skipping it structurally for that one known
                // turn, rather than guessing from reply content, avoids the false trigger without
                // touching the length threshold this same check relies on everywhere else.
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
                if (!cmd.Attachments.Any(a => a.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase)))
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
                    // Deliberately NOT cmd.RouteTo = val here: RouteTo is the agent-routing
                    // selector elsewhere ("If null, runs locally"), and this request should
                    // run locally. Stash the requested path(s) in Payload instead so the
                    // load_artifact handler knows exactly what was asked for, even when the
                    // path can't be resolved to an Attachment yet.
                    requestedFilePaths.Add(val.Trim('"'));
                    break;

                case "[BOARD]":
                case "[COMMAND]":
                case "[PASS":
                    break;
                case "ACTION":
                    // Handle action if needed
                    break;
                case "MESSAGE":
                    // Handle message if needed
                    break;
                case "CORRELATIONID":
                case "CORRELATION_ID":
                    cmd.CorrelationId = val;
                    break;            }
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

/*
    public static BackchannelCommand? ParseEmbeddedCommand(string rawText, string senderName)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return null;

        // 1. Prefer a structured [COMMAND]...[/COMMAND] block when present - it carries an
        // explicit, intentionally-authored payload (e.g. a short turn prompt), whereas the
        // [PASS: Name] shorthand below falls back to dumping the entire raw response as the
        // message. A response can legitimately contain both (e.g. a human-readable [PASS: X]
        // marker alongside the machine-readable [COMMAND] block that actually encodes the
        // routing), so the structured block must win rather than being shadowed by the shorthand.
        var commandFromBlock = TryParseCommandBlock(rawText, senderName);
        if (commandFromBlock != null)
            return commandFromBlock;

        // 2. Fall back to the [PASS: AgentName] shorthand only when no [COMMAND] block was found
        // (or the block didn't yield a usable command).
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

    private static BackchannelCommand? TryParseCommandBlock(string rawText, string senderName)
    {
        var match = Regex.Match(rawText, @"\[COMMAND\]([\s\S]*?)\[\/COMMAND\]", RegexOptions.IgnoreCase);
        if (!match.Success)
            return null;

        var blockContent = match.Groups[1].Value.Trim();

        try
        {
            var cmd = JsonSerializer.Deserialize<BackchannelCommand>(blockContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (cmd != null && !string.IsNullOrWhiteSpace(cmd.Command))
            {
                if (string.IsNullOrWhiteSpace(cmd.From))
                    cmd.From = senderName;
                return cmd;
            }
        }
        catch (JsonException)
        {
        }

        string? routeTo = null;
        string? action = null;
        string? message = null;

        var lines = blockContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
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
                    routeTo = val;
                    break;
                case "ACTION":
                    action = val;
                    break;
                case "MESSAGE":
                    message = val;
                    break;
            }
        }

        var payloadText = message ?? action ?? blockContent;

        if (!string.IsNullOrWhiteSpace(routeTo))
        {
            return new BackchannelCommand
            {
                Command = "chat_request",
                RouteTo = routeTo,
                From = senderName,
                Payload = JsonDocument.Parse(JsonSerializer.Serialize(new
                {
                    message = payloadText
                })).RootElement
            };
        }

        return null;
    }
*/    
}