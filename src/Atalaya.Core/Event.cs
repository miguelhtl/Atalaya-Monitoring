namespace Atalaya.Core;

public class Event
{
    public Guid EventId { get; set; }
    public Guid SystemId { get; set; }
    public EventKind Kind { get; set; }
    public string Name { get; set; } = string.Empty;
    public double? Value { get; set; }
    public string? Unit { get; set; }
    public string? State { get; set; }
    public string? Payload { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset ReceivedAt { get; set; }
}