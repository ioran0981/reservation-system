using Microsoft.Extensions.Logging;
using SharedKernel.Application;

namespace ReservationSystem.Application.Contracts.AppServices.Reservations;

public abstract class CreateReservationAppServiceBase(ILogger logger)
    : AppServiceBase<CreateReservationCommand, CreateReservationResponse>(logger);

public sealed record CreateReservationCommand(Guid ResourceId, string CustomerId, DateTimeOffset Start, DateTimeOffset End);

public sealed record CreateReservationResponse(Guid ReservationId, Guid ResourceId, DateTimeOffset Start, DateTimeOffset End);
