using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public sealed class TimeSlot : ValueObject
{
    public TimeSlot(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
        {
            throw new TimeSlotException("Invalid time slot", $"End ({end:o}) must be after start ({start:o})");
        }

        Start = start;
        End = end;
    }

    public DateTimeOffset Start { get; }

    public DateTimeOffset End { get; }

    // Half-open interval ([Start, End)): back-to-back slots don't count as overlapping.
    public bool Overlaps(TimeSlot other) => Start < other.End && other.Start < End;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}
