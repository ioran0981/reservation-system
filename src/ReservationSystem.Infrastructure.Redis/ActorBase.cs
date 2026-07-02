namespace ReservationSystem.Infrastructure.Redis;

public abstract class ActorBase<TState> : IActorLifecycle, IDisposable
    where TState : class, new()
{
    private IRedisService? _redis;
    private string? _lockKey;
    private string? _lockValue;

    protected ActorBase(string actorId)
    {
        ActorId = actorId;
    }

    protected string ActorId { get; }

    protected TState State { get; private set; } = new();

    private string StateKey => $"{typeof(TState).Name}:{ActorId}";

    async Task IActorLifecycle.OnActivateAsync()
    {
        State = await Redis.GetAsync<TState>(StateKey) ?? new TState();
    }

    void IActorLifecycle.AttachLock(IRedisService redis, string lockKey, string lockValue)
    {
        _redis = redis;
        _lockKey = lockKey;
        _lockValue = lockValue;
    }

    public void Dispose()
    {
        if (_redis is not null && _lockKey is not null && _lockValue is not null)
        {
            _redis.LockRelease(_lockKey, _lockValue);
        }
    }

    protected async Task SaveStateAsync() => await Redis.SaveAsync(StateKey, State);

    private IRedisService Redis => _redis ?? throw new InvalidOperationException(
        $"Actor {typeof(TState).Name}:{ActorId} was used before being activated by IActorFactory");
}
