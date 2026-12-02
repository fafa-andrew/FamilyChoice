using System.Text.Json;
using Application.Abstractions.Cache;
using Domain.DI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Infrastructure.Cache;

[AutoRegister(ServiceLifetime.Singleton)]
public sealed class RedisCache : ICache, IAsyncDisposable
{
    private readonly Lazy<Task<ConnectionMultiplexer>> _connection;

    public RedisCache(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Redis connection string is missing.");

        var options = ConfigurationOptions.Parse(connectionString);
        options.AbortOnConnectFail = false;
        _connection = new Lazy<Task<ConnectionMultiplexer>>(() => ConnectionMultiplexer.ConnectAsync(options));
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var database = await GetDatabaseAsync();
        var value = await database.StringGetAsync(key);
        if (!value.HasValue) return default;

        var json = value.ToString();
        return JsonSerializer.Deserialize<T>(json);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        if (ttl <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(ttl));

        var json = JsonSerializer.Serialize(value);
        var database = await GetDatabaseAsync();
        await database.StringSetAsync(key, json, ttl);
    }

    public async Task RemoveAsync(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var database = await GetDatabaseAsync();
        await database.KeyDeleteAsync(key);
    }

    private async Task<IDatabase> GetDatabaseAsync()
    {
        var connection = await _connection.Value;
        return connection.GetDatabase();
    }

    public async ValueTask DisposeAsync()
    {
        if (!_connection.IsValueCreated) return;

        var connection = await _connection.Value;
        await connection.DisposeAsync();
    }
}
