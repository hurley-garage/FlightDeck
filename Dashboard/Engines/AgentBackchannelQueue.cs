using System.Threading.Channels;
using Dashboard.Models.Backchannel;

namespace Dashboard.Engines;

public sealed class AgentBackchannelQueue : IDisposable
{
    private readonly Channel<BackchannelCommand> _channel;
    private readonly CancellationTokenSource _cts = new();
    private readonly AgentEngine _engine;
    private readonly Func<BackchannelCommand, Task> _commandHandler;

    public AgentBackchannelQueue(AgentEngine engine, Func<BackchannelCommand, Task> commandHandler)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        _commandHandler = commandHandler ?? throw new ArgumentNullException(nameof(commandHandler));

        _channel = Channel.CreateUnbounded<BackchannelCommand>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

        Task.Run(ProcessQueueAsync);
    }

    public void Enqueue(BackchannelCommand command)
    {
        _channel.Writer.TryWrite(command);
    }

    private async Task ProcessQueueAsync()
    {
        var reader = _channel.Reader;

        try
        {
            // When _cts is cancelled on Dispose, WaitToReadAsync throws OperationCanceledException
            while (await reader.WaitToReadAsync(_cts.Token))
            {
                while (reader.TryRead(out var cmd))
                {
                    try
                    {
                        _engine.AppendBackchannelLog(
                            $"QUEUE_EXEC [{cmd.Command}]",
                            $"CorrelationId: {cmd.CorrelationId ?? "none"} | From: {cmd.From ?? "manual"}\nPayload: {cmd.Payload?.GetRawText()}");

                        await _commandHandler(cmd);

                        _engine.AppendBackchannelLog(
                            $"QUEUE_COMPLETE [{cmd.Command}]",
                            $"MessageId: {cmd.MessageId} completed.");
                    }
                    catch (Exception ex)
                    {
                        _engine.AppendBackchannelLog(
                            $"QUEUE_ERROR [{cmd.Command}]",
                            ex.ToString());
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful shutdown on app exit or agent disposal
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}