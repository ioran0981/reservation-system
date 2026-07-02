using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public sealed class ResourceId(Guid id) : ValueObject
{
    private readonly Guid _id = id;

    private ResourceId()
        : this(Guid.NewGuid())
    {
    }

    public static ResourceId New => new();

    public static implicit operator Guid(ResourceId resourceId) => resourceId._id;

    public static implicit operator ResourceId(Guid value) => new(value);

    public override string ToString() => _id.ToString();

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return _id;
    }
}
