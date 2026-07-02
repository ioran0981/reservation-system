using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public interface IReservationsRepository : IRepository<Reservation, ReservationId>
{
    Task<IReadOnlyCollection<Reservation>> GetActiveByResourceAsync(ResourceId resourceId, CancellationToken ct);
}
