using Microsoft.Extensions.Logging;
using SharedKernel.Application;

namespace ReservationSystem.Application.Contracts.AppServices.Reservations;

public abstract class GetResourceAvailabilityAppServiceBase(ILogger logger)
    : AppServiceBase<GetResourceAvailabilityQuery, GetResourceAvailabilityResponse>(logger);

public sealed record GetResourceAvailabilityQuery(Guid ResourceId);

public sealed record ReservedSlotDto(DateTimeOffset Start, DateTimeOffset End);

public sealed record GetResourceAvailabilityResponse(Guid ResourceId, IReadOnlyCollection<ReservedSlotDto> ReservedSlots);
