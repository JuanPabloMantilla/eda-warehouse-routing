using MassTransit;
using WcsCore.Messages;
using WcsCore.RoutingEngine.IServices;

namespace WcsCore.RoutingEngine.Consumers;

public class ScanDetectedConsumer : IConsumer<ScanDetected>
{
    private readonly ILogger<ScanDetectedConsumer> _logger;
    private readonly IBoxTracker _boxTracker;
    private readonly ITopologyMap _topologyMap;

    public ScanDetectedConsumer(
        ILogger<ScanDetectedConsumer> logger,
        IBoxTracker boxTracker,
        ITopologyMap topologyMap)
    {
        _logger = logger;
        _boxTracker = boxTracker;
        _topologyMap = topologyMap;
    }

    public async Task Consume(ConsumeContext<ScanDetected> context)
    {
        var message = context.Message;

        if (string.IsNullOrWhiteSpace(message.Barcode))
        {
            _logger.LogWarning("Empty reading received at scanner {ScannerId}", message.ScannerId);
            return;
        }

        if (!_boxTracker.TryGetDestination(message.Barcode, out var targetScannerId) || targetScannerId == null)
        {
            _logger.LogWarning("Orphan box detected. Barcode {Barcode} has no assigned destination in memory.", message.Barcode);
            return;
        }

        _logger.LogInformation("Calculating optimal route for box {Barcode} from {ScannerId} to terminal node {TargetScannerId}",
            message.Barcode, message.ScannerId, targetScannerId);

        var segmentId = _topologyMap.GetNextSection(message.ScannerId, targetScannerId);

        var divertCommand = new DivertBox
        {
            CommandId = Guid.NewGuid(),
            Barcode = message.Barcode,
            ScannerId = message.ScannerId,
            SegmentId = segmentId,
            Timestamp = message.Timestamp
        };

        await context.Publish(divertCommand);

        _logger.LogInformation("Route resolved for {Barcode}. Commanded diversion to segment {SegmentId}",
            message.Barcode, segmentId);
    }
}