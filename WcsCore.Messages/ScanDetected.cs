namespace WcsCore.Messages
{
    public record ScanDetected
    {
        public required Guid EventId { get; init; }
        public required string Barcode { get; init; }
        public required string ScannerId { get; init; }
        public DateTimeOffset Timestamp { get; init; }
    }
}
