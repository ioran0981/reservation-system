using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReservationSystem.Application.Contracts.Actors;
using StackExchange.Redis;

namespace ReservationSystem.Infrastructure.Redis;

public static class RedisInfrastructureModule
{
    public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(connectionString));
        services.AddSingleton<IRedisService, RedisService>();

        return services;
    }

    public static IServiceCollection AddActors(this IServiceCollection services)
    {
        services.AddSingleton(_ =>
        {
            var registry = new ActorRegistry();
            registry.Register<IResourceActor>(actorId => new ResourceActor(actorId));
            return registry;
        });
        services.AddScoped<IActorFactory, ActorFactory>();

        return services;
    }
}
