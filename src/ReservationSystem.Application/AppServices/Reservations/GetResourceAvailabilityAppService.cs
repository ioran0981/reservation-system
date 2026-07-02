using Microsoft.Extensions.Logging;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;
using SharedKernel.Application;

namespace ReservationSystem.Application.AppServices.Reservations;

public sealed class GetResourceAvailabilityAppService(
    IReservationsRepository reservationsRepository,
    ILogger<GetResourceAvailabilityAppService> logger)
    : GetResourceAvailabilityAppServiceBase(logger)
{
    protected override async Task<Result<GetResourceAvailabilityResponse, AppError>> TryHandleAsync(
        GetResourceAvailabilityQuery request, CancellationToken ct)
    {
        ResourceId resourceId = request.ResourceId;
        var reservations = await reservationsRepository.GetActiveByResourceAsync(resourceId, ct);

        var slots = reservations
            .Select(r => new ReservedSlotDto(r.TimeSlot.Start, r.TimeSlot.End))
            .ToList();

        return new GetResourceAvailabilityResponse(resourceId, slots);
    }
}
