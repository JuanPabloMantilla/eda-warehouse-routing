using MassTransit;
using WcsCore.Messages;
using WcsCore.RoutingEngine.IServices;

namespace WcsCore.RoutingEngine.Consumers;

public class BoxRegisteredConsumer : IConsumer<BoxRegistered>
{
    private readonly ILogger<BoxRegisteredConsumer> _logger;
    private readonly IBoxTracker _boxTracker;

    public BoxRegisteredConsumer(
        ILogger<BoxRegisteredConsumer> logger,
        IBoxTracker boxTracker)
    {
        _logger = logger;
        _boxTracker = boxTracker;
    }

    public Task Consume(ConsumeContext<BoxRegistered> context)
    {
        var msg = context.Message;

        _boxTracker.RegisterBox(msg.Barcode, msg.TargetScannerId);

        _logger.LogInformation("Box {Barcode} registered in memory. Final destination assigned: {TargetScannerId}",
            msg.Barcode, msg.TargetScannerId);

        return Task.CompletedTask;
    }
}