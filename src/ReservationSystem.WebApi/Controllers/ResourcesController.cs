using Microsoft.AspNetCore.Mvc;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.WebApi.Extensions;

namespace ReservationSystem.WebApi.Controllers;

[ApiController]
[Route("resources")]
public class ResourcesController : ControllerBase
{
    [HttpGet("{id:guid}/availability")]
    public async Task<IActionResult> GetAvailability(
        Guid id,
        [FromServices] GetResourceAvailabilityAppServiceBase appService,
        CancellationToken ct)
    {
        var result = await appService.HandleAsync(new GetResourceAvailabilityQuery(id), ct);
        return result.Match<IActionResult>(Ok, this.MapHttpError);
    }
}
