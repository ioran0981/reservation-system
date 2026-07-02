using Microsoft.Extensions.Logging;
using ReservationSystem.Application.Contracts.Actors;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;
using SharedKernel.Application;

namespace ReservationSystem.Application.AppServices.Reservations;

public sealed class CancelReservationAppService(
    IActorFactory actorFactory,
    IReservationsRepository reservationsRepository,
    ILogger<CancelReservationAppService> logger)
    : CancelReservationAppServiceBase(logger)
{
    protected override async Task<Result<CancelReservationResponse, AppError>> TryHandleAsync(
        CancelReservationCommand request, CancellationToken ct)
    {
        ReservationId reservationId = request.ReservationId;
        var reservation = await reservationsRepository.LoadAsync(reservationId, ct);
        if (reservation is null)
        {
            return NotFoundError("Reservation not found", $"No reservation with id {request.ReservationId}");
        }

        IResourceActor resourceActor;
        try
        {
            resourceActor = await actorFactory.GetActor<IResourceActor>(reservation.ResourceId.ToString());
        }
        catch (ActorLockException)
        {
            return BusinessRuleError("Resource busy", "Another request for this resource is in flight, try again");
        }

        using (resourceActor)
        {
            reservation.Cancel();
            await resourceActor.Release(reservation.Id);
            await reservationsRepository.SaveAsync(reservation, ct);
        }

        Logger.LogInformation("Reservation {ReservationId} cancelled", reservation.Id);

        return new CancelReservationResponse(reservation.Id, true);
    }
}
