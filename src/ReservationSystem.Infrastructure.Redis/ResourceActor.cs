using ReservationSystem.Application.Contracts.Actors;
using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Infrastructure.Redis;

public sealed class ResourceActor(string actorId) : ActorBase<ResourceState>(actorId), IResourceActor
{
    public async Task<bool> TryReserve(Guid reservationId, TimeSlot slot)
    {
        var conflict = State.ReservedSlots
            .Select(reserved => new TimeSlot(reserved.Start, reserved.End))
            .Any(existing => existing.Overlaps(slot));

        if (conflict)
        {
            return false;
        }

        State.ReservedSlots.Add(new ReservedSlot(reservationId, slot.Start, slot.End));
        await SaveStateAsync();
        return true;
    }

    public async Task Release(Guid reservationId)
    {
        State.ReservedSlots.RemoveAll(reserved => reserved.ReservationId == reservationId);
        await SaveStateAsync();
    }

    public Task<IReadOnlyCollection<TimeSlot>> GetReservedSlots() =>
        Task.FromResult<IReadOnlyCollection<TimeSlot>>(
            State.ReservedSlots.Select(reserved => new TimeSlot(reserved.Start, reserved.End)).ToList());
}
