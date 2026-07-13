namespace WcsCore.TelemetryWorker.Data;

public class TelemetryRecord
{
    public Guid Id { get; set; }
    public required string EventType { get; set; }
    public required string Barcode { get; set; }
    public required string LocationId { get; set; }
    public string? ZoneId { get; set; }
    public required string Payload { get; set; }
    public DateTimeOffset Timestamp { get; set; }
}