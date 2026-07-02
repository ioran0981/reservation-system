using ReservationSystem.Application.Contracts.Actors;

namespace ReservationSystem.Infrastructure.Redis;

public sealed class ActorFactory(IRedisService redis, ActorRegistry registry) : IActorFactory
{
    private static readonly TimeSpan LockTtl = TimeSpan.FromMinutes(5);

    public async Task<TActor> GetActor<TActor>(string id)
        where TActor : class, IDisposable
    {
        var lockKey = $"lock:actor:{typeof(TActor).Name}:{id}";
        var lockValue = Guid.NewGuid().ToString("N");

        if (!await redis.LockAcquireAsync(lockKey, lockValue, LockTtl))
        {
            throw new ActorLockException(typeof(TActor).Name, id);
        }

        var actor = (TActor)registry.Construct(typeof(TActor), id);

        if (actor is not IActorLifecycle lifecycle)
        {
            throw new InvalidOperationException($"Actor {typeof(TActor).Name} does not implement {nameof(IActorLifecycle)}");
        }

        lifecycle.AttachLock(redis, lockKey, lockValue);
        await lifecycle.OnActivateAsync();

        return actor;
    }
}
