namespace HackerNewsApi.Application.Interfaces;

public interface IStoryCache
{
    Task<T?> GetAsync<T>(int key);
    Task SetAsync<T>(int key, T value, TimeSpan ttl);
}
