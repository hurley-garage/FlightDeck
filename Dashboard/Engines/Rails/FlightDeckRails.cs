namespace Dashboard.Engines.Rails;

public enum RailHook
{
    BeforeTurn,
    BeforeCommand,
    AfterCommand,
    AfterTurn
}

public enum RailFailAction
{
    Block,
    PauseWorkspace,
    LogOnly,
    RejectAndReturn,
    Custom
}

public sealed record RailContext(
    string WorkspaceId,
    string AgentName,
    RailHook Hook,
    string? CommandName,
    string? Payload,
    IReadOnlyDictionary<string, string> StateSnapshot
);

public sealed record RailResult(
    bool Passed,
    string? Reason = null,
    IReadOnlyDictionary<string, string>? Details = null
)
{
    public static RailResult Pass() => new(true);

    public static RailResult Fail(string reason, IReadOnlyDictionary<string, string>? details = null)
        => new(false, reason, details);
}

public interface IFlightDeckRail
{
    string Name { get; }
    IReadOnlyList<RailHook> Hooks { get; }
    RailResult Evaluate(RailContext context);
}

public sealed class NonEmptyPayloadRail : IFlightDeckRail
{
    private static readonly HashSet<string> _payloadOptionalCommands = new(StringComparer.OrdinalIgnoreCase)
    {
        "boot_identity",
        "load_current_artifact",
        "do_job",
        "job"
    };

    public string Name => "NonEmptyPayload";
    public IReadOnlyList<RailHook> Hooks { get; } = [RailHook.BeforeCommand];

    public RailResult Evaluate(RailContext context)
    {
        if (!string.IsNullOrWhiteSpace(context.CommandName) &&
            _payloadOptionalCommands.Contains(context.CommandName))
        {
            return RailResult.Pass();
        }

        return string.IsNullOrWhiteSpace(context.Payload)
            ? RailResult.Fail($"Empty payload for command '{context.CommandName ?? "unknown"}'.")
            : RailResult.Pass();
    }
}
