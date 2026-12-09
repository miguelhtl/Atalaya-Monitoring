using System.Text.Json;
using Atalaya.Core;

namespace Atalaya.Api.Dtos;

public class CreateEventRequest
{
    public Guid EventId { get; set; }
    public EventKind Kind {get; set; }
    public string Name { get; set; } = string.Empty;
    public double? Value { get; set; }
    public string? Unit { get; set; }
    public string? State { get; set; }
    public JsonElement? Payload { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}