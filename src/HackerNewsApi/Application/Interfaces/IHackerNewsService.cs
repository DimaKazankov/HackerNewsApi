using HackerNewsApi.Application.Models;

namespace HackerNewsApi.Application.Interfaces;

public interface IHackerNewsService
{
    Task<IReadOnlyList<StoryResponse>> GetBestStoriesAsync(int count, CancellationToken cancellationToken = default);
}
