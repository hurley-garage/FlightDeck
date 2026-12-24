using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dashboard.Models;
using Dashboard.Models.Backchannel;
using Dashboard.Services;
using Dashboard.ViewModels;
using Dashboard.Engines.Rails;

namespace Dashboard.Engines;

public sealed class AgentBackchannelCommandHandler
{
    // The fixed, distinctive first line of the boot-identity handshake prompt sent below - shared
    // with AgentViewModel so it can recognize "the message I'm about to send is the boot ack
    // prompt" and tell AgentResponseProtocolHandler to suppress the "forgot the marker" recovery
    // nudge for that one reply. Confirmed 2026-09-12: that nudge's length-based heuristic
    // (no marker + >500 chars) false-fired on Spock's boot ack simply because it verbosely echoed
    // back all five ingested identity variables, which then triggered a second, cascading failure
    // (see AgentResponseProtocolHandler's [COMMAND]-schema check). Matching on this exact,
    // self-authored prompt text is a structural signal, not a guess at LLM reply content.
    public const string BootIdentityPromptMarker = "NEW SESSION — HARD RESET — NO MEMORY";

    private readonly AgentEngine _agentEngine;
    private readonly Func<string> _getAgentName;
    private readonly Func<string?> _getActiveDirectory;
    private readonly Func<string, string?, IEnumerable<AgentViewModel>>? _peerResolver;
    private readonly Func<string, string, Task> _notifyUi;
    private readonly Action<AttachmentItem> _attachFile;
    private readonly Func<string, bool, Task> _sendMessage;
    private static readonly IFlightDeckRail[] _beforeCommandRails =
    [
        new NonEmptyPayloadRail()
    ];


    public AgentBackchannelCommandHandler(
        AgentEngine agentEngine,
        Func<string> getAgentName,
        Func<string?> getActiveDirectory,
        Func<string, string?, IEnumerable<AgentViewModel>>? peerResolver,
        Func<string, string, Task> notifyUi,
        Action<AttachmentItem> attachFile,
        Func<string, bool, Task> sendMessage)
    {
        _agentEngine = agentEngine ?? throw new ArgumentNullException(nameof(agentEngine));
        _getAgentName = getAgentName ?? throw new ArgumentNullException(nameof(getAgentName));
        _getActiveDirectory = getActiveDirectory ?? throw new ArgumentNullException(nameof(getActiveDirectory));
        _peerResolver = peerResolver;
        _notifyUi = notifyUi ?? throw new ArgumentNullException(nameof(notifyUi));
        _attachFile = attachFile ?? throw new ArgumentNullException(nameof(attachFile));
        _sendMessage = sendMessage ?? throw new ArgumentNullException(nameof(sendMessage));
    }

    private async Task LogAsync(string tag, string message)
    {
        _agentEngine.AppendBackchannelLog(tag, message);
        await _notifyUi(tag, message);
    }

    public async Task ExecuteCommandAsync(BackchannelCommand cmd)
    {
        var agentName = _getAgentName();
        var routeTarget = cmd.RouteTo?.ToString()?.Trim();

        // 1. Forwarding to peer(s) if routeto is specified
        if (!string.IsNullOrWhiteSpace(routeTarget))
        {
            var targetPeers = _peerResolver?.Invoke(routeTarget, agentName)?.ToList();

            if (targetPeers != null && targetPeers.Count > 0)
            {
                foreach (var peer in targetPeers)
                {
                    await LogAsync("ROUTED_OUT", $"Forwarding [{cmd.Command}] to {peer.AgentName} (via '{routeTarget}')");

                    var json = JsonSerializer.Serialize(cmd);
                    var peerCmd = JsonSerializer.Deserialize<BackchannelCommand>(json)!;

                    peerCmd.RouteTo = "";
                    peer.EnqueueExternalCommand(peerCmd);
                }
                return;
            }
        }

        // 2. Local execution (runs locally if routeto resolved to self or was unspecified)
        var rootDir = AgentEngine.GetRootDirectory();

        await LogAsync("LOCAL_EXEC", $"Executing [{cmd.Command}] on {agentName}: {cmd.ToString()}");

        // BeforeCommand rails (LogOnly for initial smoke test)
        var railContext = new RailContext(
            WorkspaceId: "local",
            AgentName: agentName,
            Hook: RailHook.BeforeCommand,
            CommandName: cmd.Command,
            Payload: cmd.Payload?.GetRawText(),
            StateSnapshot: new Dictionary<string, string>()
        );

        foreach (var rail in _beforeCommandRails)
        {
            var result = rail.Evaluate(railContext);
            if (!result.Passed)
            {
                await LogAsync("RAIL_LOG_ONLY", $"[{rail.Name}] {result.Reason}");
            }
        }

        switch (cmd.Command.ToLowerInvariant())
        {
            case "append_file":
                await HandleAppendFileCommandAsync(rootDir, cmd);
                break;
            case "chat_request":
                await HandleChatRequestCommandAsync(rootDir, cmd);
                break;
            case "boot_identity":
                await HandleBootIdentityCommandAsync();
                break;

            case "load_artifact":
                await HandleLoadArtifactCommandAsync(rootDir, cmd);
                break;

            case "load_current_artifact":
                await HandleLoadCurrentArtifactCommandAsync(rootDir);
                break;

            case "stage_artifact":
                await HandleStageArtifactCommandAsync(rootDir, agentName, cmd);
                break;

            /* case "":
                //await HandleStageArtifactCommandAsync(rootDir, agentName, cmd);
                foreach(var attachment in cmd.Attachments )
                {
                    try{
                    var jsoncmd = File.ReadAllText(attachment.RawBytes + "");
                    var cmd2 = JsonSerializer.Deserialize<BackchannelCommand>(jsoncmd);
                     //_backchannelQueue.Enqueue(cmd)
                    await ExecuteCommandAsync(cmd2);
                }
                 catch(Exception ex)
                {
                await _notifyUi($"Error: {ex.ToString()}", "");
                }
                 }
                break; */

            case "promote_artifact":
                await HandlePromoteArtifactCommandAsync(rootDir, agentName, cmd);
                break;

            case "do_job":
            case "job":
                await HandleDoJobCommandAsync(rootDir, agentName, cmd);
                break;

            default:
                await LogAsync($"EXEC [{cmd.Command}]", cmd.Payload?.GetRawText() ?? "(no payload)");
                break;
        }
    }

    private async Task HandleAppendFileCommandAsync(string rootDir, BackchannelCommand cmd)
    {
        if (cmd.Payload.HasValue &&
            cmd.Payload.Value.TryGetProperty("path", out var pathElem) &&
            cmd.Payload.Value.TryGetProperty("content", out var contentElem))
        {
            var relPath = pathElem.GetString();
            var content = contentElem.GetString();

            if (!string.IsNullOrWhiteSpace(relPath) && content != null)
            {
                var resolvedRelPath = ResolveAppendPath(relPath);
                LibrarianService.AppendArtifact(rootDir, resolvedRelPath, content);
                await LogAsync("APPEND_FILE", $"Appended entry to '{resolvedRelPath}'");

                // If this same reply also carried a [COMMAND] block glued onto the end of the
                // append (against protocol, but seen repeatedly in practice - e.g. ChristianWolff
                // appending its audit and immediately emitting do_job in one message), execute
                // that command now instead of just nudging. Confirmed 2026-09-09: the generic
                // "continue to your next action" nudge is not reliable here - the agent can see
                // its own prior message already contains the [COMMAND] block, conclude it already
                // fired, and never resend it, silently stalling the pipeline. Running the
                // already-parsed command directly closes that gap without a second round trip
                // through the model.
                if (cmd.Payload.Value.TryGetProperty("followUpCommand", out var followUpElem) &&
                    followUpElem.ValueKind == JsonValueKind.String)
                {
                    var followUpJson = followUpElem.GetString();
                    if (!string.IsNullOrWhiteSpace(followUpJson))
                    {
                        BackchannelCommand? followUpCmd = null;
                        try
                        {
                            followUpCmd = JsonSerializer.Deserialize<BackchannelCommand>(followUpJson, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });
                        }
                        catch (JsonException)
                        {
                        }

                        if (followUpCmd != null && !string.IsNullOrWhiteSpace(followUpCmd.Command))
                        {
                            if (string.IsNullOrWhiteSpace(followUpCmd.From))
                                followUpCmd.From = cmd.From;
                            if (string.IsNullOrWhiteSpace(followUpCmd.CorrelationId))
                                followUpCmd.CorrelationId = Guid.NewGuid().ToString("N");

                            await LogAsync("FOLLOWUP_EXEC", $"Reply also carried [COMMAND] after its [APPEND_TO] - executing [{followUpCmd.Command}] directly instead of nudging: followUpCmd.Command.ToString().");
                            await ExecuteCommandAsync(followUpCmd);
                            return;
                        }
                    }
                }

                // append_file is a silent local write - unlike chat_request/load_artifact it never
                // sends anything to the LLM, so without a nudge here the agent has no way to take
                // its next turn (request the next chapter, write the next section, or hand off) and
                // the whole pipeline just stalls after every append. The nudge text must be
                // non-empty: SendMessageAsync no-ops on an empty prompt when there are no pending
                // attachments (see AgentViewModel.SendMessageAsync's early-return guard), so an
                // empty-string nudge here would silently do nothing.
                var nudge = $"Saved to '{Path.GetFileName(resolvedRelPath)}'. Continue to your next action per the protocol.";
                await LogAsync("CHAT_SEND", $"Prompt: \"{nudge}\"");
                await _sendMessage(nudge, false);
                return;
            }
        }

        await LogAsync("APPEND_WARN", "Invalid payload for append_file (expected 'path' and 'content').");
    }

    /// <summary>
    /// Decides where an append_file path actually lands. Mirrors the convention
    /// LibrarianService.StageArtifact already uses for artifact paths: a path already rooted
    /// under a known top-level workspace folder (Jobs/, Lesson/, Brain/, State/, SandBoxes/,
    /// AgentConfigs/) is left exactly as given - this is what keeps existing, already-working
    /// calls (e.g. "Brain/TicTacToe4x4/StrategyMemory_Spock.md") resolving exactly as before.
    /// Anything else - in practice, a bare filename like "TARS_BookReview.md" - is placed under
    /// the agent's configured ActiveDirectory (from AgentConfig, e.g. "Brain/Experiments") instead
    /// of landing at the workspace root. This intentionally checks "is it already a fully-qualified
    /// path" FIRST and only falls back to the ActiveDirectory prefix for the remainder - doing it
    /// the other way around (ActiveDirectory-first) would double-prefix every already-qualified
    /// path (e.g. "Brain/Experiments/Brain/TicTacToe4x4/...") and break everything that already works.
    /// </summary>
    private string ResolveAppendPath(string relPath)
    {
        var normalized = relPath.Replace('\\', '/').TrimStart('/');

        var isAlreadyRooted =
            normalized.StartsWith("Jobs/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("Lesson/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("Brain/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("State/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("SandBoxes/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("AgentConfigs/", StringComparison.OrdinalIgnoreCase);

        if (isAlreadyRooted)
            return normalized;

        var activeDirectory = (_getActiveDirectory() ?? "Brain/Experiments").Replace('\\', '/').Trim('/');
        return $"{activeDirectory}/{normalized}";
    }

    private async Task HandleChatRequestCommandAsync(string rootDir, BackchannelCommand cmd)
    {
        if (cmd.Payload?.TryGetProperty("attachments", out var atts) == true && atts.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in atts.EnumerateArray())
            {
                if (item.TryGetProperty("path", out var pathElem))
                {
                    var relPath = pathElem.GetString();
                    if (!string.IsNullOrWhiteSpace(relPath))
                    {
                        var fullPath = Path.IsPathRooted(relPath) ? relPath : Path.Combine(rootDir, relPath);
                        if (File.Exists(fullPath))
                        {
                            _attachFile(AttachmentItem.FromFile(fullPath));
                            await LogAsync("ATTACHED", $"Loaded '{fullPath}'");
                        }
                        else
                        {
                            await LogAsync("ATTACH_WARN", $"Attachment not found: {fullPath}");
                        }
                    }
                }
            }
        }
        else
        {
            if (cmd.Attachments != null && cmd.Attachments.Any())
            {
                foreach(var attachment in cmd.Attachments)
                {
                    _attachFile(AttachmentItem.FromFile(attachment.FilePath + ""));
                    await LogAsync("ATTACHED", $"Loaded '{attachment.FilePath}'");
                }
            }
        }

        string? message = null;
        if (cmd.Payload?.TryGetProperty("message", out var msgElem) == true)
        {
            message = msgElem.GetString();
        }
        else if (cmd.Payload?.TryGetProperty("prompt", out var promptElem) == true)
        {
            message = promptElem.GetString();
        }

        if (!string.IsNullOrWhiteSpace(message) || (cmd.Attachments != null && cmd.Attachments.Any()))
        {
            await LogAsync("CHAT_SEND", $"Prompt: \"{message}\", Attachments: {cmd.Attachments?.Count}");
            await _sendMessage(message + "", false);
        }
        else if (cmd.Payload?.TryGetProperty("paths", out var pathsElem) == true && pathsElem.ValueKind == JsonValueKind.Array)
        {
            // This specifically came from a [REQUEST_FILE] whose path(s) failed to resolve to an
            // attachment (File.Exists false somewhere upstream) - payload.paths is only ever set
            // by that code path (found 2026-09-09: TARS requested a chapter file with a typo'd
            // filename, and the pipeline went completely silent with zero trace of why). Surface
            // the failure back to the agent so it gets a chance to notice, re-check the manifest,
            // and retry - instead of dropping the turn with no explanation anywhere in the logs.
            var failedPaths = new List<string>();
            foreach (var p in pathsElem.EnumerateArray())
            {
                var s = p.GetString();
                if (!string.IsNullOrWhiteSpace(s)) failedPaths.Add(s);
            }

            var failureNudge = failedPaths.Count > 0
                ? $"File not found: {string.Join(", ", failedPaths.Select(p => $"'{p}'"))}. Check the exact filename against the manifest (spelling, spaces, underscores) and try again."
                : "The file you requested could not be found. Please check the exact filename and try again.";

            await LogAsync("CHAT_SEND_FAILED", failureNudge);
            await _sendMessage(failureNudge, false);
        }
        // else: nothing resolved AND nothing actually failed to resolve either - this is the
        // normal case for a plain conversational reply that isn't itself a directive (e.g. TARS's
        // boot acknowledgment). Stay silent here, exactly as before this whole fix: nudging on
        // every such reply caused a real infinite loop (found 2026-09-09, live run) - the agent
        // has nothing to "retry", so it just kept replying conversationally, forever re-triggering
        // the same nudge. This case must do nothing and wait for the next real turn to arrive from
        // elsewhere in the pipeline (e.g. the Manager's do_job kickoff).
    }

    private async Task HandleDoJobCommandAsync(string rootDir, string agentName, BackchannelCommand cmd)
    {
        var currentTag = cmd.Tag ?? "INIT";
        var jobSheetPath = cmd.JobSheet;

        if (string.IsNullOrWhiteSpace(jobSheetPath))
        {
            await LogAsync("JOB_ERROR", "Missing 'jobSheet' in command.");
            return;
        }

        var sourceDir = LibrarianService.ResolveAndRequireWithinRoot(rootDir, Path.Combine("SandBoxes", LibrarianService.RequireBareFileName(agentName, "Agent name")), "Sandbox directory");
        var fullPath = Path.IsPathRooted(jobSheetPath)
            ? jobSheetPath
            : Path.Combine(sourceDir, jobSheetPath);

        if (!File.Exists(fullPath))
        {
            await LogAsync("JOB_ERROR", $"JobSheet not found: {fullPath}");
            return;
        }

        var json = await File.ReadAllTextAsync(fullPath);
        using var doc = JsonDocument.Parse(json);

        // Guard: do_job job sheets must be a single JSON object (either a "state_machine"
        // sheet or a "command" sheet). JsonElement.TryGetProperty THROWS (not "returns false")
        // when called on a non-object, so without this check a job sheet accidentally saved
        // as an array (e.g. copy-pasted from a *Handoff.json batch file, which legitimately
        // uses arrays via BackchannelCommand.Parse) crashes with a cryptic
        // "requires an element of type 'Object'..." error that the queue swallows silently.
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            await LogAsync("JOB_ERROR",
                $"JobSheet '{jobSheetPath}' has a root of type {doc.RootElement.ValueKind}, but do_job requires a single JSON object " +
                "with a 'state_machine' or 'command' property. " +
                "(Array-formatted batches like *Handoff.json are only valid for manual/paste loading, not for 'jobSheet' references.)");
            return;
        }

        // Case A: Manager State-Machine Advance (Job_Manager.json)
        if (doc.RootElement.TryGetProperty("state_machine", out var stateMachine) &&
            stateMachine.TryGetProperty(currentTag, out var nextActions))
        {
            await LogAsync("STATE_ADVANCE", $"Advancing state machine from [{currentTag}]");

            var nextCommands = JsonSerializer.Deserialize<List<BackchannelCommand>>(nextActions.GetRawText(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (nextCommands != null)
            {
                foreach (var nextCmd in nextCommands)
                {
                    if (string.IsNullOrWhiteSpace(nextCmd.From))
                        nextCmd.From = agentName;

                    if (string.IsNullOrWhiteSpace(nextCmd.JobSheet))
                        nextCmd.JobSheet = jobSheetPath;

                    await ExecuteCommandAsync(nextCmd);
                }
            }
            return;
        }

        // Case B: Specialist Single-Command Execution (Job_Player_X.json, Job_Book_Reviewer.json, etc.)
        if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("command", out _))
        {
            if (doc.RootElement.TryGetProperty("prompt", out var promptElem))
            {
                var promptText = promptElem.GetString();
                if (!string.IsNullOrWhiteSpace(promptText))
                {
                    await LogAsync("CHAT_SEND", $"Prompt: \"{promptText}\"");
                    await _sendMessage(promptText, false);
                }
            }

            var sheetCmd = JsonSerializer.Deserialize<BackchannelCommand>(doc.RootElement.GetRawText(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (sheetCmd != null)
            {
                if (string.IsNullOrWhiteSpace(sheetCmd.From))
                    sheetCmd.From = agentName;

                await LogAsync("JOB_EXEC", $"Completed [{currentTag}] on {agentName}. Executing return action.: {sheetCmd.ToString()}");
                await ExecuteCommandAsync(sheetCmd);
                return;
            }
        }

        // Case C: Fallback to payload return_tag if specified
        await LogAsync("JOB_EXEC", $"Completed stage [{currentTag}] on {agentName}");

        if (cmd.Payload.HasValue && cmd.Payload.Value.TryGetProperty("return_tag", out var returnTagElem))
        {
            var nextTag = returnTagElem.GetString() ?? currentTag;
            //var managerSheet = cmd.Payload.Value.TryGetProperty("manager_sheet", out var ms)
            //    ? ms.GetString()
            //    : "Jobs/Job_Manager.json";


        cmd.Payload.Value.TryGetProperty("manager_sheet", out var ms);
        var managerSheet = ms.ToString();

        if (string.IsNullOrWhiteSpace(managerSheet))
        {
            // NOTE: this used to say "Missing 'jobSheet' in command." � copy-pasted from the
            // unrelated check above and misleading here, since this path is about the
            // payload's 'manager_sheet' field, not the top-level 'jobSheet'.
            await LogAsync("JOB_ERROR", "Missing 'manager_sheet' in payload.");
            return;
        }

        var managerJobSheetSourceDir = LibrarianService.ResolveAndRequireWithinRoot(rootDir, Path.Combine("SandBoxes", LibrarianService.RequireBareFileName(agentName, "Agent name")), "Sandbox directory");
        var managerJobSheetFullPath = Path.IsPathRooted(managerSheet)
            ? managerSheet
            : Path.Combine(managerJobSheetSourceDir, managerSheet);

        if (!File.Exists(managerJobSheetFullPath))
        {
            await LogAsync("JOB_ERROR", $"JobSheet not found: {managerJobSheetFullPath}");
            return;
        }



            var returnCmd = new BackchannelCommand
            {
                Command = "do_job",
                RouteTo = "Manager",
                JobSheet = managerSheet,
                Tag = nextTag,
                From = agentName
            };

            await LogAsync("JOB_RETURN", $"Sent [{nextTag}] back to Manager");
            await ExecuteCommandAsync(returnCmd);
        }
    }

    private async Task HandleBootIdentityCommandAsync()
    {
        var agent = _agentEngine.Settings.Agent;
        var identityPrompt =
            $"{BootIdentityPromptMarker}\n" +
            $"Treat this as a completely fresh session. Do not use previous conversation context or saved memory.\n" +
            $"Only use information provided from this point forward.\n" +
            $"Variables for you to ingest:\n" +
            $"ActiveRole: \"{agent?.Designation ?? _getAgentName()}\"\n" +
            $"Focus: \"{agent?.Focus ?? "General"}\"\n" +
            $"RootDir: \"{AgentEngine.GetRootDirectory()}\"\n" +
            $"ActiveDirectory: \"{agent?.ActiveDirectory ?? "Brain/Experiments"}\"\n" +
            $"AgentName: \"{_getAgentName()}\"";

        await _sendMessage(identityPrompt, false);
        await LogAsync("BOOT", "Identity handshake sent.");
    }

    private async Task HandleLoadArtifactCommandAsync(string rootDir, BackchannelCommand cmd)
    {
        cmd.Command = "chat_request";
        await HandleChatRequestCommandAsync(rootDir, cmd);
                //await LogAsync("LOAD_ARTIFACT", $"Loaded '{Path.GetFileName(fullPath)}'.");
        //await LogAsync("LOAD_ARTIFACT", "No valid artifact found.");
    }

    private async Task HandleLoadCurrentArtifactCommandAsync(string rootDir)
    {
        var agent = _agentEngine.Settings.Agent;
        var artifactRelPath = agent?.CurrentArtifact;

        if (!string.IsNullOrWhiteSpace(artifactRelPath))
        {
            var fullPath = Path.IsPathRooted(artifactRelPath)
                ? artifactRelPath
                : Path.Combine(rootDir, artifactRelPath);

            if (File.Exists(fullPath))
            {
                _attachFile(AttachmentItem.FromFile(fullPath));
                await _sendMessage(string.Empty, true);
                await LogAsync("LOAD_CURRENT_ARTIFACT", $"Loaded '{Path.GetFileName(fullPath)}'.");
                return;
            }
        }

        await LogAsync("LOAD_CURRENT_ARTIFACT", "No valid current artifact configured or found.");
    }

    private async Task HandleStageArtifactCommandAsync(string rootDir, string agentName, BackchannelCommand cmd)
    {
        if (cmd.Payload.HasValue && cmd.Payload.Value.TryGetProperty("path", out var pathElem))
        {
            var path = pathElem.GetString()!;
            LibrarianService.StageArtifact(rootDir, path, agentName);
            await LogAsync("STAGED", $"Staged '{Path.GetFileName(path)}' into SandBoxes/{agentName}/");
        }
    }

    private async Task HandlePromoteArtifactCommandAsync(string rootDir, string agentName, BackchannelCommand cmd)
    {
        if (cmd.Payload.HasValue && cmd.Payload.Value.TryGetProperty("file", out var fileElem))
        {
            var file = fileElem.GetString()!;
            var dest = cmd.Payload.Value.TryGetProperty("destination", out var destElem)
                ? destElem.GetString()!
                : _getActiveDirectory() ?? "Brain/Experiments";

            LibrarianService.PromoteArtifact(rootDir, agentName, file, dest);
            await LogAsync("PROMOTED", $"Promoted '{file}' to Brain/{dest}/");
        }
    }
}