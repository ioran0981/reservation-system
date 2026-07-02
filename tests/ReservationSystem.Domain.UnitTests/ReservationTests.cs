using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Domain.UnitTests;

public class ReservationTests
{
    private static readonly TimeSlot Slot = new(
        new DateTimeOffset(2026, 8, 1, 10, 0, 0, TimeSpan.Zero),
        new DateTimeOffset(2026, 8, 1, 11, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_Sets_Status_To_Confirmed_And_Raises_ReservationCreated()
    {
        var resourceId = ResourceId.New;

        var reservation = Reservation.Create(resourceId, "customer-1", Slot);

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
        Assert.Equal(resourceId, reservation.ResourceId);
        var raised = Assert.Single(reservation.Events);
        var created = Assert.IsType<ReservationCreated>(raised);
        Assert.Equal((Guid)reservation.Id, created.ReservationId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Throws_When_CustomerId_Is_Missing(string? customerId)
    {
        Assert.Throws<ReservationException>(() => Reservation.Create(ResourceId.New, customerId!, Slot));
    }

    [Fact]
    public void Cancel_Sets_Status_To_Cancelled_And_Raises_ReservationCancelled()
    {
        var reservation = Reservation.Create(ResourceId.New, "customer-1", Slot);
        reservation.ClearEvents();

        reservation.Cancel();

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
        var raised = Assert.Single(reservation.Events);
        Assert.IsType<ReservationCancelled>(raised);
    }

    [Fact]
    public void Cancel_Throws_When_Already_Cancelled()
    {
        var reservation = Reservation.Create(ResourceId.New, "customer-1", Slot);
        reservation.Cancel();

        Assert.Throws<ReservationException>(() => reservation.Cancel());
    }
}
