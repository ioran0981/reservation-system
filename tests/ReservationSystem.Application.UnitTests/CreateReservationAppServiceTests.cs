using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using ReservationSystem.Application.AppServices.Reservations;
using ReservationSystem.Application.Contracts.Actors;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;
using SharedKernel.Application;

namespace ReservationSystem.Application.UnitTests;

public class CreateReservationAppServiceTests
{
    private readonly IActorFactory _actorFactory = Substitute.For<IActorFactory>();
    private readonly IReservationsRepository _repository = Substitute.For<IReservationsRepository>();
    private readonly IResourceActor _resourceActor = Substitute.For<IResourceActor>();
    private readonly CreateReservationAppService _sut;

    public CreateReservationAppServiceTests()
    {
        _actorFactory.GetActor<IResourceActor>(Arg.Any<string>()).Returns(Task.FromResult(_resourceActor));
        _sut = new CreateReservationAppService(
            _actorFactory, _repository, new CreateReservationManager(), NullLogger<CreateReservationAppService>.Instance);
    }

    [Fact]
    public async Task Returns_Response_And_Persists_When_Slot_Is_Free()
    {
        _resourceActor.TryReserve(Arg.Any<Guid>(), Arg.Any<TimeSlot>()).Returns(true);

        var result = await _sut.HandleAsync(ValidCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        await _repository.Received(1).SaveAsync(Arg.Any<Reservation>(), Arg.Any<CancellationToken>());
        _resourceActor.Received(1).Dispose();
    }

    [Fact]
    public async Task Returns_BusinessRuleError_When_Slot_Overlaps()
    {
        _resourceActor.TryReserve(Arg.Any<Guid>(), Arg.Any<TimeSlot>()).Returns(false);

        var result = await _sut.HandleAsync(ValidCommand(), CancellationToken.None);

        Assert.IsType<BusinessRuleError>(GetError(result));
        await _repository.DidNotReceive().SaveAsync(Arg.Any<Reservation>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns_BusinessRuleError_When_Actor_Lock_Cannot_Be_Acquired()
    {
        _actorFactory.GetActor<IResourceActor>(Arg.Any<string>())
            .Returns<Task<IResourceActor>>(_ => throw new ActorLockException(nameof(IResourceActor), "resource-1"));

        var result = await _sut.HandleAsync(ValidCommand(), CancellationToken.None);

        Assert.IsType<BusinessRuleError>(GetError(result));
    }

    private static CreateReservationCommand ValidCommand() => new(
        Guid.NewGuid(),
        "customer-1",
        new DateTimeOffset(2026, 8, 1, 10, 0, 0, TimeSpan.Zero),
        new DateTimeOffset(2026, 8, 1, 11, 0, 0, TimeSpan.Zero));

    private static AppError? GetError(Result<CreateReservationResponse, AppError> result) =>
        result.Match(_ => (AppError?)null, error => error);
}
