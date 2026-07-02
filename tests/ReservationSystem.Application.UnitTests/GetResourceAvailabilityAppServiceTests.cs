using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using ReservationSystem.Application.AppServices.Reservations;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Application.UnitTests;

public class GetResourceAvailabilityAppServiceTests
{
    private readonly IReservationsRepository _repository = Substitute.For<IReservationsRepository>();
    private readonly GetResourceAvailabilityAppService _sut;

    public GetResourceAvailabilityAppServiceTests()
    {
        _sut = new GetResourceAvailabilityAppService(_repository, NullLogger<GetResourceAvailabilityAppService>.Instance);
    }

    [Fact]
    public async Task Returns_Reserved_Slots_For_Resource()
    {
        var resourceId = ResourceId.New;
        var slot = new TimeSlot(
            new DateTimeOffset(2026, 8, 1, 10, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 8, 1, 11, 0, 0, TimeSpan.Zero));
        var reservation = Reservation.Create(resourceId, "customer-1", slot);

        _repository.GetActiveByResourceAsync(resourceId, Arg.Any<CancellationToken>())
            .Returns(new List<Reservation> { reservation });

        var result = await _sut.HandleAsync(new GetResourceAvailabilityQuery(resourceId), CancellationToken.None);

        var response = result.Match(r => r, _ => (GetResourceAvailabilityResponse?)null);

        Assert.NotNull(response);
        var reservedSlot = Assert.Single(response.ReservedSlots);
        Assert.Equal(slot.Start, reservedSlot.Start);
        Assert.Equal(slot.End, reservedSlot.End);
    }

    [Fact]
    public async Task Returns_Empty_Collection_When_No_Reservations_Exist()
    {
        var resourceId = ResourceId.New;
        _repository.GetActiveByResourceAsync(resourceId, Arg.Any<CancellationToken>())
            .Returns(new List<Reservation>());

        var result = await _sut.HandleAsync(new GetResourceAvailabilityQuery(resourceId), CancellationToken.None);

        var response = result.Match(r => r, _ => (GetResourceAvailabilityResponse?)null);
        Assert.NotNull(response);
        Assert.Empty(response.ReservedSlots);
    }
}
