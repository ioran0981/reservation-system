using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReservationSystem.Application;
using ReservationSystem.Application.Contracts.Actors;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;
using ReservationSystem.Infrastructure.MongoDb;
using ReservationSystem.Infrastructure.Redis;
using TestInfrastructure.Testcontainers.Fixtures;
using Xunit;

namespace ReservationSystem.IntegrationTests.Fixtures;

// Boots the same composition root as ReservationSystem.Host.Program, pointed at real
// Testcontainers-backed Mongo + Redis, so these tests exercise production DI wiring too.
public sealed class ReservationSystemFixture : IAsyncLifetime
{
    private readonly MongoDbFixture _mongo = new();
    private readonly RedisFixture _redis = new();
    private ServiceProvider _provider = null!;

    public CreateReservationAppServiceBase CreateReservation => _provider.GetRequiredService<CreateReservationAppServiceBase>();

    public CancelReservationAppServiceBase CancelReservation => _provider.GetRequiredService<CancelReservationAppServiceBase>();

    public GetResourceAvailabilityAppServiceBase GetResourceAvailability => _provider.GetRequiredService<GetResourceAvailabilityAppServiceBase>();

    public IActorFactory ActorFactory => _provider.GetRequiredService<IActorFactory>();

    public IReservationsRepository ReservationsRepository => _provider.GetRequiredService<IReservationsRepository>();

    public async Task InitializeAsync()
    {
        await Task.WhenAll(_mongo.InitializeAsync(), _redis.InitializeAsync());

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Redis"] = _redis.ConnectionString,
                ["ConnectionStrings:Mongo"] = _mongo.ConnectionString,
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services
            .AddActors()
            .AddRedisCache(configuration)
            .RegisterMongoDbRepositories(configuration)
            .RegisterApplicationServices();

        _provider = services.BuildServiceProvider();
    }

    public async Task DisposeAsync()
    {
        await _provider.DisposeAsync();
        await Task.WhenAll(_mongo.DisposeAsync(), _redis.DisposeAsync());
    }
}
