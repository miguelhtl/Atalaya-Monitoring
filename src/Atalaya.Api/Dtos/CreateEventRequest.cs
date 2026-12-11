using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Atalaya.Core;

namespace Atalaya.Api.Dtos;

public class CreateEventRequest
{
    [Required]
    public Guid? EventId { get; set; }
    [Required]
    public EventKind? Kind {get; set; }
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    public double? Value { get; set; }
    [StringLength(20)]
    public string? Unit { get; set; }
    [StringLength(50)]
    public string? State { get; set; }
    public JsonElement? Payload { get; set; }
    [Required]
    public DateTimeOffset? OccurredAt { get; set; }
}