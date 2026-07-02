namespace ReservationSystem.Infrastructure.Redis;

// Non-generic hooks ActorFactory can call on any ActorBase<TState> without knowing TState.
internal interface IActorLifecycle
{
    Task OnActivateAsync();

    void AttachLock(IRedisService redis, string lockKey, string lockValue);
}
