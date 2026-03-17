using HackerNewsApi.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace HackerNewsApi.Infrastructure.Cache;

public sealed class MemoryStoryCache(IMemoryCache cache) : IStoryCache
{
    public Task<T?> GetAsync<T>(int key)
    {
        cache.TryGetValue(key, out T? value);
        return Task.FromResult(value);
    }

    public Task SetAsync<T>(int key, T value, TimeSpan ttl)
    {
        cache.Set(key, value, ttl);
        return Task.CompletedTask;
    }
}
