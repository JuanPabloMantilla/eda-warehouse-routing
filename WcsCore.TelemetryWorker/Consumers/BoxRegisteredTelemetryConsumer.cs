using MassTransit;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using WcsCore.Messages;
using WcsCore.TelemetryWorker.Data;

namespace WcsCore.TelemetryWorker.Consumers;

public class BoxRegisteredTelemetryConsumer : IConsumer<BoxRegistered>
{
    private readonly TelemetryDbContext _dbContext;
    private readonly ILogger<BoxRegisteredTelemetryConsumer> _logger;

    public BoxRegisteredTelemetryConsumer(TelemetryDbContext dbContext, ILogger<BoxRegisteredTelemetryConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<BoxRegistered> context)
    {
        var cmd = context.Message;

        var record = new TelemetryRecord
        {
            Id = Guid.NewGuid(),
            EventType = nameof(BoxRegistered),
            Barcode = cmd.Barcode,
            LocationId = "",
            ZoneId = cmd.TargetScannerId,
            Payload = JsonSerializer.Serialize(cmd),
            Timestamp = cmd.Timestamp
        };

        _dbContext.TelemetryLogs.Add(record);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("SQL Server insert: [BoxRegistered] Caja {Barcode} -> Destination assigned: {TargetScannerId}",
            cmd.Barcode, cmd.TargetScannerId);
    }
}