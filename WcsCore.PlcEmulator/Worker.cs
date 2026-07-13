using MassTransit;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WcsCore.Messages;

namespace WcsCore.PlcEmulator;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IBus _bus;

    private readonly string[] _validDestinations =
    {
        "ST01ID01", "ST01ID02", "ST01ID03",
        "ST02ID01", "ST02ID02", "ST02ID03"
    };

    public Worker(ILogger<Worker> logger, IBus bus)
    {
        _logger = logger;
        _bus = bus;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Initial delay to allow infrastructure to boot
        await Task.Delay(5000, stoppingToken);
        _logger.LogInformation("Starting Virtual Factory: Injecting traffic (WMS + PLC)...");

        long boxCounter = 1;
        var random = new Random();

        while (!stoppingToken.IsCancellationRequested)
        {
            var barcode = $"BX-{boxCounter:D5}";
            var targetId = _validDestinations[random.Next(_validDestinations.Length)];

            var registerEvent = new BoxRegistered
            {
                EventId = Guid.NewGuid(),
                Barcode = barcode,
                TargetScannerId = targetId,
                Timestamp = DateTimeOffset.UtcNow
            };
            await _bus.Publish(registerEvent, stoppingToken);
            _logger.LogInformation("[ERP Sim] Registered box {Barcode} to destination {Target}", barcode, targetId);

            // Simulate physical movement of the box on the conveyor belt
            await Task.Delay(500, stoppingToken);

            var scanEvent = new ScanDetected
            {
                EventId = Guid.NewGuid(),
                Barcode = barcode,
                ScannerId = "ET01ID01",
                Timestamp = DateTimeOffset.UtcNow
            };
            await _bus.Publish(scanEvent, stoppingToken);
            _logger.LogInformation("[PLC Sim] Laser detected box {Barcode} at ET01ID01", barcode);

            boxCounter++;

            // Plant injection frequency
            await Task.Delay(2000, stoppingToken);
        }
    }
}