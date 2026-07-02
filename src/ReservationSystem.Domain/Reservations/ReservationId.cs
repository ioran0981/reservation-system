using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public sealed class ReservationId(Guid id) : ValueObject
{
    private readonly Guid _id = id;

    private ReservationId()
        : this(Guid.NewGuid())
    {
    }

    public static ReservationId New => new();

    public static implicit operator Guid(ReservationId reservationId) => reservationId._id;

    public static implicit operator ReservationId(Guid value) => new(value);

    public override string ToString() => _id.ToString();

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return _id;
    }
}
