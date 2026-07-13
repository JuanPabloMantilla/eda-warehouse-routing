using MassTransit;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using WcsCore.Messages;
using WcsCore.TelemetryWorker.Data;

namespace WcsCore.TelemetryWorker.Consumers;

public class ScanDetectedTelemetryConsumer : IConsumer<ScanDetected>
{
    private readonly TelemetryDbContext _dbContext;
    private readonly ILogger<ScanDetectedTelemetryConsumer> _logger;

    public ScanDetectedTelemetryConsumer(TelemetryDbContext dbContext, ILogger<ScanDetectedTelemetryConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ScanDetected> context)
    {
        var msg = context.Message;

        var record = new TelemetryRecord
        {
            Id = Guid.NewGuid(),
            EventType = nameof(ScanDetected),
            Barcode = msg.Barcode,
            LocationId = msg.ScannerId,
            Payload = JsonSerializer.Serialize(msg),
            Timestamp = msg.Timestamp
        };

        _dbContext.TelemetryLogs.Add(record);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("SQL Server insert: [ScanDetected] Box {Barcode} at {ScannerId}", msg.Barcode, msg.ScannerId);
    }
}