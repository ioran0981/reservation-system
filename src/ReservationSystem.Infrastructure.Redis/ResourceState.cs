using MessagePack;

namespace ReservationSystem.Infrastructure.Redis;

[MessagePackObject]
public sealed record ReservedSlot(
    [property: Key(0)] Guid ReservationId,
    [property: Key(1)] DateTimeOffset Start,
    [property: Key(2)] DateTimeOffset End);

[MessagePackObject]
public sealed class ResourceState
{
    [Key(0)]
    public List<ReservedSlot> ReservedSlots { get; set; } = [];
}
