using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Application.Contracts.Actors;

public interface IResourceActor : IDisposable
{
    Task<bool> TryReserve(Guid reservationId, TimeSlot slot);

    Task Release(Guid reservationId);

    Task<IReadOnlyCollection<TimeSlot>> GetReservedSlots();
}
