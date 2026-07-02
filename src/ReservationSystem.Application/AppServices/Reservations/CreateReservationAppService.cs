using Microsoft.Extensions.Logging;
using ReservationSystem.Application.Contracts.Actors;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;
using SharedKernel.Application;

namespace ReservationSystem.Application.AppServices.Reservations;

public sealed class CreateReservationAppService(
    IActorFactory actorFactory,
    IReservationsRepository reservationsRepository,
    CreateReservationManager createReservationManager,
    ILogger<CreateReservationAppService> logger)
    : CreateReservationAppServiceBase(logger)
{
    protected override async Task<Result<CreateReservationResponse, AppError>> TryHandleAsync(
        CreateReservationCommand request, CancellationToken ct)
    {
        ResourceId resourceId = request.ResourceId;
        var timeSlot = new TimeSlot(request.Start, request.End);
        var reservation = createReservationManager.Run(resourceId, request.CustomerId, timeSlot);

        IResourceActor resourceActor;
        try
        {
            resourceActor = await actorFactory.GetActor<IResourceActor>(resourceId.ToString());
        }
        catch (ActorLockException)
        {
            return BusinessRuleError("Resource busy", "Another request for this resource is in flight, try again");
        }

        using (resourceActor)
        {
            var reserved = await resourceActor.TryReserve(reservation.Id, timeSlot);
            if (!reserved)
            {
                return BusinessRuleError("Time slot unavailable", "The resource is already reserved for an overlapping time slot");
            }

            await reservationsRepository.SaveAsync(reservation, ct);
        }

        Logger.LogInformation("Reservation {ReservationId} created for resource {ResourceId}", reservation.Id, resourceId);

        return new CreateReservationResponse(reservation.Id, resourceId, timeSlot.Start, timeSlot.End);
    }
}
