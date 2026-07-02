namespace ReservationSystem.Infrastructure.Redis;

public interface IRedisService
{
    Task<T?> GetAsync<T>(string key)
        where T : class;

    Task SaveAsync<T>(string key, T value)
        where T : class;

    Task<bool> LockAcquireAsync(string key, string value, TimeSpan ttl);

    void LockRelease(string key, string value);
}
