using Microsoft.Extensions.Logging;
using SharedKernel.Application;

namespace ReservationSystem.Application.Contracts.AppServices.Reservations;

public abstract class CancelReservationAppServiceBase(ILogger logger)
    : AppServiceBase<CancelReservationCommand, CancelReservationResponse>(logger);

public sealed record CancelReservationCommand(Guid ReservationId);

public sealed record CancelReservationResponse(Guid ReservationId, bool Cancelled);
