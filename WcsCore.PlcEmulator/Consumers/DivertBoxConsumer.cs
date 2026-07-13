using MassTransit;
using Microsoft.Extensions.Logging;
using WcsCore.Messages;

namespace WcsCore.PlcEmulator.Consumers;

public class DivertBoxConsumer : IConsumer<DivertBox>
{
    private readonly ILogger<DivertBoxConsumer> _logger;

    public DivertBoxConsumer(ILogger<DivertBoxConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<DivertBox> context)
    {
        var cmd = context.Message;

        // Calculate round-trip latency
        var latencyMs = (DateTimeOffset.UtcNow - cmd.Timestamp).TotalMilliseconds;

        if (string.IsNullOrWhiteSpace(cmd.SegmentId))
        {
            _logger.LogWarning("Corrupted command from Routing Engine. Missing SegmentId for {Barcode}", cmd.Barcode);
            return Task.CompletedTask;
        }

        _logger.LogInformation(
            "[MBA -> PLC] Writing OPC UA | Box: {Barcode} at {ScannerId} -> Activate: {SegmentId} | Total Latency: {Latency:F2} ms",
            cmd.Barcode, cmd.ScannerId, cmd.SegmentId, latencyMs);

        return Task.CompletedTask;
    }
}