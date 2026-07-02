using ReservationSystem.IntegrationTests.Fixtures;
using Xunit;

namespace ReservationSystem.IntegrationTests.Collections;

[CollectionDefinition(Name)]
public class ReservationSystemCollection : ICollectionFixture<ReservationSystemFixture>
{
    public const string Name = "ReservationSystem Collection";
}
