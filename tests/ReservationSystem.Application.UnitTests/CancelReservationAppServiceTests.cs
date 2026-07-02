using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using ReservationSystem.Application.AppServices.Reservations;
using ReservationSystem.Application.Contracts.Actors;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;
using SharedKernel.Application;

namespace ReservationSystem.Application.UnitTests;

public class CancelReservationAppServiceTests
{
    private static readonly TimeSlot Slot = new(
        new DateTimeOffset(2026, 8, 1, 10, 0, 0, TimeSpan.Zero),
        new DateTimeOffset(2026, 8, 1, 11, 0, 0, TimeSpan.Zero));

    private readonly IActorFactory _actorFactory = Substitute.For<IActorFactory>();
    private readonly IReservationsRepository _repository = Substitute.For<IReservationsRepository>();
    private readonly IResourceActor _resourceActor = Substitute.For<IResourceActor>();
    private readonly CancelReservationAppService _sut;

    public CancelReservationAppServiceTests()
    {
        _actorFactory.GetActor<IResourceActor>(Arg.Any<string>()).Returns(Task.FromResult(_resourceActor));
        _sut = new CancelReservationAppService(_actorFactory, _repository, NullLogger<CancelReservationAppService>.Instance);
    }

    [Fact]
    public async Task Returns_NotFoundError_When_Reservation_Does_Not_Exist()
    {
        _repository.LoadAsync(Arg.Any<ReservationId>(), Arg.Any<CancellationToken>()).Returns((Reservation?)null);

        var result = await _sut.HandleAsync(new CancelReservationCommand(Guid.NewGuid()), CancellationToken.None);

        var error = result.Match(_ => (AppError?)null, e => e);
        Assert.IsType<NotFoundError>(error);
    }

    [Fact]
    public async Task Cancels_Releases_Actor_And_Persists_When_Reservation_Exists()
    {
        var reservation = Reservation.Create(ResourceId.New, "customer-1", Slot);
        _repository.LoadAsync(Arg.Any<ReservationId>(), Arg.Any<CancellationToken>()).Returns(reservation);

        var result = await _sut.HandleAsync(new CancelReservationCommand(reservation.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
        await _resourceActor.Received(1).Release(reservation.Id);
        await _repository.Received(1).SaveAsync(reservation, Arg.Any<CancellationToken>());
    }
}
