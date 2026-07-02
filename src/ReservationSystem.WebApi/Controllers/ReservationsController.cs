using Microsoft.AspNetCore.Mvc;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.WebApi.Extensions;

namespace ReservationSystem.WebApi.Controllers;

[ApiController]
[Route("reservations")]
public class ReservationsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromServices] CreateReservationAppServiceBase appService,
        [FromBody] CreateReservationCommand command,
        CancellationToken ct)
    {
        var result = await appService.HandleAsync(command, ct);
        return result.Match<IActionResult>(
            response => CreatedAtAction(nameof(Create), new { id = response.ReservationId }, response),
            this.MapHttpError);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromServices] CancelReservationAppServiceBase appService,
        CancellationToken ct)
    {
        var result = await appService.HandleAsync(new CancelReservationCommand(id), ct);
        return result.Match<IActionResult>(Ok, this.MapHttpError);
    }
}
