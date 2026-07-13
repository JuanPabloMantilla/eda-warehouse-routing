using MassTransit;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using WcsCore.Messages;
using WcsCore.TelemetryWorker.Data;

namespace WcsCore.TelemetryWorker.Consumers;

public class DivertBoxTelemetryConsumer : IConsumer<DivertBox>
{
    private readonly TelemetryDbContext _dbContext;
    private readonly ILogger<DivertBoxTelemetryConsumer> _logger;

    public DivertBoxTelemetryConsumer(TelemetryDbContext dbContext, ILogger<DivertBoxTelemetryConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DivertBox> context)
    {
        var cmd = context.Message;

        var record = new TelemetryRecord
        {
            Id = Guid.NewGuid(),
            EventType = nameof(DivertBox),
            Barcode = cmd.Barcode,
            LocationId = cmd.ScannerId,
            ZoneId = cmd.SegmentId,
            Payload = JsonSerializer.Serialize(cmd),
            Timestamp = cmd.Timestamp
        };

        _dbContext.TelemetryLogs.Add(record);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("SQL Server insert: [DivertBox] Box {Barcode} -> Segment assigned: {SegmentId}",
            cmd.Barcode, cmd.SegmentId);
    }
}