using StackExchange.Redis;
using Testcontainers.Redis;
using Xunit;

namespace TestInfrastructure.Testcontainers.Fixtures;

public sealed class RedisFixture : IAsyncLifetime
{
    private readonly RedisContainer _container = new RedisBuilder("redis:7.4-alpine")
        .WithName($"reservation-system-redis-test-{Guid.NewGuid():N}")
        .WithCleanUp(true)
        .WithAutoRemove(true)
        .Build();

    public IConnectionMultiplexer Multiplexer { get; private set; } = null!;

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Multiplexer = await ConnectionMultiplexer.ConnectAsync(ConnectionString);
    }

    public async Task DisposeAsync()
    {
        await Multiplexer.CloseAsync();
        await _container.DisposeAsync();
    }
}
