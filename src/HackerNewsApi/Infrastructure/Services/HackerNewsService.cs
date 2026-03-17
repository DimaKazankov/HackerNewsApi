using HackerNewsApi.Application.Configuration;
using HackerNewsApi.Application.Interfaces;
using HackerNewsApi.Application.Models;
using Microsoft.Extensions.Options;

namespace HackerNewsApi.Infrastructure.Services;

public sealed class HackerNewsService(
    IHackerNewsHttpClient httpClient,
    IStoryCache cache,
    IOptions<HackerNewsConfig> options) : IHackerNewsService
{
    private readonly TimeSpan _storyCacheTtl = TimeSpan.FromSeconds(options.Value.StoryCacheTtlSeconds);

    public async Task<IReadOnlyList<StoryResponse>> GetBestStoriesAsync(int count, CancellationToken cancellationToken = default)
    {
        var ids = await httpClient.GetBestStoryIdsAsync(cancellationToken);

        var tasks = ids.Take(count).Select(id => GetStoryAsync(id, cancellationToken));
        var stories = await Task.WhenAll(tasks);

        return stories
            .Where(s => s is not null)
            .OrderByDescending(s => s!.Score)
            .ToList()!;
    }

    private async Task<StoryResponse?> GetStoryAsync(int id, CancellationToken cancellationToken)
    {
        var cached = await cache.GetAsync<StoryResponse>(id);
        if (cached is not null)
            return cached;

        var item = await httpClient.GetItemAsync(id, cancellationToken);
        if (item is null)
            return null;

        var story = new StoryResponse(
            Title: item.Title ?? string.Empty,
            Uri: item.Url ?? string.Empty,
            PostedBy: item.By ?? string.Empty,
            Time: DateTimeOffset.FromUnixTimeSeconds(item.Time).ToString("yyyy-MM-ddTHH:mm:sszzz"),
            Score: item.Score,
            CommentCount: item.Descendants
        );

        await cache.SetAsync(id, story, _storyCacheTtl);
        return story;
    }
}
