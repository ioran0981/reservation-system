using MongoDB.Driver;
using Testcontainers.MongoDb;
using Xunit;

namespace TestInfrastructure.Testcontainers.Fixtures;

public sealed class MongoDbFixture : IAsyncLifetime
{
    private readonly MongoDbContainer _container = new MongoDbBuilder("mongo:8.0")
        .WithName($"reservation-system-mongo-test-{Guid.NewGuid():N}")
        .WithCleanUp(true)
        .WithAutoRemove(true)
        .Build();

    public IMongoDatabase Database { get; private set; } = null!;

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Database = new MongoClient(ConnectionString).GetDatabase("reservation-system-tests");
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();
}
