using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Domain.UnitTests;

public class TimeSlotTests
{
    [Fact]
    public void Constructor_Throws_When_End_Is_Before_Start()
    {
        var start = DateTimeOffset.UtcNow;
        var end = start.AddMinutes(-1);

        var ex = Assert.Throws<TimeSlotException>(() => new TimeSlot(start, end));
        Assert.Equal("Invalid time slot", ex.Title);
    }

    [Fact]
    public void Constructor_Throws_When_End_Equals_Start()
    {
        var instant = DateTimeOffset.UtcNow;

        Assert.Throws<TimeSlotException>(() => new TimeSlot(instant, instant));
    }

    [Fact]
    public void Overlaps_Returns_True_For_Intersecting_Slots()
    {
        var a = new TimeSlot(At(10, 0), At(11, 0));
        var b = new TimeSlot(At(10, 30), At(11, 30));

        Assert.True(a.Overlaps(b));
        Assert.True(b.Overlaps(a));
    }

    [Fact]
    public void Overlaps_Returns_False_For_Back_To_Back_Slots()
    {
        var a = new TimeSlot(At(10, 0), At(11, 0));
        var b = new TimeSlot(At(11, 0), At(12, 0));

        Assert.False(a.Overlaps(b));
        Assert.False(b.Overlaps(a));
    }

    [Fact]
    public void Overlaps_Returns_False_For_Disjoint_Slots()
    {
        var a = new TimeSlot(At(9, 0), At(10, 0));
        var b = new TimeSlot(At(14, 0), At(15, 0));

        Assert.False(a.Overlaps(b));
    }

    [Fact]
    public void Equal_Slots_Have_Value_Equality()
    {
        var start = At(9, 0);
        var end = At(10, 0);

        var a = new TimeSlot(start, end);
        var b = new TimeSlot(start, end);

        Assert.Equal(a, b);
        Assert.True(a == b);
    }

    private static DateTimeOffset At(int hour, int minute) =>
        new(2026, 8, 1, hour, minute, 0, TimeSpan.Zero);
}
