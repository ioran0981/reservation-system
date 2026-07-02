using MessagePack;
using StackExchange.Redis;

namespace ReservationSystem.Infrastructure.Redis;

public sealed class RedisService(IConnectionMultiplexer multiplexer) : IRedisService
{
    // Only delete the lock if it still holds the value we set - a naive DEL would risk releasing
    // a lock that expired and was already re-acquired by someone else.
    private const string SafeReleaseScript = """
        if redis.call("get", KEYS[1]) == ARGV[1] then
            return redis.call("del", KEYS[1])
        else
            return 0
        end
        """;

    private IDatabase Database => multiplexer.GetDatabase();

    public async Task<T?> GetAsync<T>(string key)
        where T : class
    {
        var bytes = await Database.StringGetAsync(key);
        return bytes.IsNullOrEmpty ? null : MessagePackSerializer.Deserialize<T>(bytes!);
    }

    public async Task SaveAsync<T>(string key, T value)
        where T : class
    {
        var bytes = MessagePackSerializer.Serialize(value);
        await Database.StringSetAsync(key, bytes);
    }

    public async Task<bool> LockAcquireAsync(string key, string value, TimeSpan ttl) =>
        await Database.StringSetAsync(key, value, ttl, When.NotExists);

    public void LockRelease(string key, string value) =>
        Database.ScriptEvaluate(SafeReleaseScript, [key], [value]);
}
