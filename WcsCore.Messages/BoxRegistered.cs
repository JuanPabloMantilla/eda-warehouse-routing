namespace WcsCore.Messages;

public record BoxRegistered
{
    public required Guid EventId { get; init; }
    public required string Barcode { get; init; }
    public required string TargetScannerId { get; init; }
    public DateTimeOffset Timestamp { get; init; }
}