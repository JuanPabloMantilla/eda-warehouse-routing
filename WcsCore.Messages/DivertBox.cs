namespace WcsCore.Messages
{
    public record DivertBox
    {
        public required Guid CommandId { get; init; }
        public required string Barcode { get; init; }
        public required string ScannerId { get; init; }
        public required string SegmentId { get; init; }
        public DateTimeOffset Timestamp { get; init; }
    }
}
