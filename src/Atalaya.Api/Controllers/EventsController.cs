using Atalaya.Api.Dtos;
using Atalaya.Core;
using Microsoft.AspNetCore.Mvc;

namespace Atalaya.Api.Controllers;

[ApiController]
[Route("api/v1/events")]
public class EventsController : ControllerBase
{
    //TEMPORAL: se reemplaza por la identidad de la API key proximamente.
    private static readonly Guid TemporarysystemId =
        Guid.Parse("00000000-0000-0000-0000-000000000001");

    [HttpPost]
    public IActionResult Post(CreateEventRequest request)
    {
        var ev = new Event
        {
            EventId = request.EventId!.Value,
            SystemId = TemporarysystemId,
            Kind = request.Kind!.Value,
            Name = request.Name,
            Value = request.Value,
            Unit = request.Unit,
            State = request.State,
            Payload = request.Payload?.GetRawText(),
            OccurredAt = request.OccurredAt!.Value,
            ReceivedAt = DateTimeOffset.UtcNow
        };

        return StatusCode(StatusCodes.Status201Created, ev);
    }
}