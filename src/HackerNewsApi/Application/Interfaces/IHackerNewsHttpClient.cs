using HackerNewsApi.Infrastructure.HttpClient;

namespace HackerNewsApi.Application.Interfaces;

public interface IHackerNewsHttpClient
{
    Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default);
    Task<HackerNewsItemDto?> GetItemAsync(int id, CancellationToken cancellationToken = default);
}
