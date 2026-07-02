using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.IntegrationTests.Collections;
using ReservationSystem.IntegrationTests.Fixtures;
using SharedKernel.Application;
using Xunit;

namespace ReservationSystem.IntegrationTests;

// The actual proof behind the README's "no double-booking" claim: real Redis + Mongo via
// Testcontainers, real distributed lock, real overlap check - no mocks anywhere in this path.
[Collection(ReservationSystemCollection.Name)]
public class ConcurrentReservationTests(ReservationSystemFixture fixture)
{
    [Fact]
    public async Task Only_One_Of_Ten_Concurrent_Requests_For_The_Same_Slot_Succeeds()
    {
        var resourceId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow.AddDays(1);
        var end = start.AddHours(1);

        var attempts = Enumerable.Range(0, 10).Select(_ => fixture.CreateReservation.HandleAsync(
            new CreateReservationCommand(resourceId, "customer-1", start, end),
            CancellationToken.None));

        var results = await Task.WhenAll(attempts);

        var successes = results.Count(r => r.IsSuccess);
        var rejections = results.Count(r => r.Match(_ => false, error => error is BusinessRuleError));

        Assert.Equal(1, successes);
        Assert.Equal(9, rejections);

        var activeReservations = await fixture.ReservationsRepository.GetActiveByResourceAsync(resourceId, CancellationToken.None);
        Assert.Single(activeReservations);
    }

    [Fact]
    public async Task Second_Overlapping_Reservation_Is_Rejected_Once_The_First_Has_Completed()
    {
        var resourceId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow.AddDays(2);
        var end = start.AddHours(1);

        var first = await fixture.CreateReservation.HandleAsync(
            new CreateReservationCommand(resourceId, "customer-1", start, end), CancellationToken.None);
        Assert.True(first.IsSuccess);

        var second = await fixture.CreateReservation.HandleAsync(
            new CreateReservationCommand(resourceId, "customer-2", start.AddMinutes(30), end.AddMinutes(30)),
            CancellationToken.None);

        var error = second.Match(_ => (AppError?)null, e => e);
        Assert.IsType<BusinessRuleError>(error);
        Assert.Equal("Time slot unavailable", error!.Title);
    }

    [Fact]
    public async Task Cancelling_A_Reservation_Frees_The_Slot_For_A_New_One()
    {
        var resourceId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow.AddDays(3);
        var end = start.AddHours(1);

        var created = await fixture.CreateReservation.HandleAsync(
            new CreateReservationCommand(resourceId, "customer-1", start, end), CancellationToken.None);
        var reservationId = created.Match(r => r.ReservationId, _ => Guid.Empty);

        var cancelled = await fixture.CancelReservation.HandleAsync(
            new CancelReservationCommand(reservationId), CancellationToken.None);
        Assert.True(cancelled.IsSuccess);

        var reCreated = await fixture.CreateReservation.HandleAsync(
            new CreateReservationCommand(resourceId, "customer-2", start, end), CancellationToken.None);

        Assert.True(reCreated.IsSuccess);
    }
}
