using HackerNewsApi.Application.Configuration;
using HackerNewsApi.Application.Interfaces;
using HackerNewsApi.Application.Models;
using HackerNewsApi.Infrastructure.HttpClient;
using HackerNewsApi.Infrastructure.Services;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace HackerNewsApi.Tests.Unit.Services;

public class HackerNewsServiceTests
{
    private readonly IHackerNewsHttpClient _httpClient = Substitute.For<IHackerNewsHttpClient>();
    private readonly IStoryCache _cache = Substitute.For<IStoryCache>();

    private HackerNewsService CreateService(int storyTtl = 600)
    {
        var options = Options.Create(new HackerNewsConfig
        {
            BaseUrl = "https://hacker-news.firebaseio.com/v0",
            StoryCacheTtlSeconds = storyTtl
        });
        return new HackerNewsService(_httpClient, _cache, options);
    }

    private void SetupColdCache(params int[] ids)
    {
        _cache.GetAsync<StoryResponse>(Arg.Any<int>()).Returns((StoryResponse?)null);
        _httpClient.GetBestStoryIdsAsync(Arg.Any<CancellationToken>()).Returns(ids);
    }

    [Fact]
    public async Task GetBestStoriesAsync_ReturnsSortedByScoreDescending()
    {
        SetupColdCache(1, 2, 3);
        _httpClient.GetItemAsync(1, Arg.Any<CancellationToken>())
                   .Returns(new HackerNewsItemDto(1, "Low score", "http://a.com", "alice", 1700000000, 100, 10));
        _httpClient.GetItemAsync(2, Arg.Any<CancellationToken>())
                   .Returns(new HackerNewsItemDto(2, "High score", "http://b.com", "bob", 1700000001, 500, 20));
        _httpClient.GetItemAsync(3, Arg.Any<CancellationToken>())
                   .Returns(new HackerNewsItemDto(3, "Mid score", "http://c.com", "carol", 1700000002, 250, 5));

        var result = await CreateService().GetBestStoriesAsync(3);

        Assert.Equal(3, result.Count);
        Assert.Equal(500, result[0].Score);
        Assert.Equal(250, result[1].Score);
        Assert.Equal(100, result[2].Score);
    }

    [Fact]
    public async Task GetBestStoriesAsync_ReturnsOnlyRequestedCount()
    {
        SetupColdCache(1, 2, 3, 4, 5);
        for (var id = 1; id <= 5; id++)
            _httpClient.GetItemAsync(id, Arg.Any<CancellationToken>())
                       .Returns(new HackerNewsItemDto(id, $"Story {id}", $"http://{id}.com", "user", 1700000000, id * 100, 0));

        var result = await CreateService().GetBestStoriesAsync(2);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetBestStoriesAsync_OnlyFetchesStoriesForRequestedCount()
    {
        SetupColdCache(1, 2, 3);
        for (var id = 1; id <= 3; id++)
            _httpClient.GetItemAsync(id, Arg.Any<CancellationToken>())
                       .Returns(new HackerNewsItemDto(id, $"Story {id}", $"http://{id}.com", "user", 1700000000, id * 100, 0));

        await CreateService().GetBestStoriesAsync(1);

        // Only the requested story is fetched, not all IDs
        await _httpClient.Received(1).GetItemAsync(1, Arg.Any<CancellationToken>());
        await _httpClient.DidNotReceive().GetItemAsync(2, Arg.Any<CancellationToken>());
        await _httpClient.DidNotReceive().GetItemAsync(3, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetBestStoriesAsync_ServesStoriesFromCacheWhenAvailable()
    {
        var story = new StoryResponse("Story", "http://a.com", "user", "2019-10-12T14:03:01+00:00", 100, 0);

        _httpClient.GetBestStoryIdsAsync(Arg.Any<CancellationToken>()).Returns([1]);
        _cache.GetAsync<StoryResponse>(1).Returns(story);

        var result = await CreateService().GetBestStoriesAsync(1);

        Assert.Single(result);
        await _httpClient.DidNotReceive().GetItemAsync(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetBestStoriesAsync_AlwaysFetchesFreshIds()
    {
        SetupColdCache(1);
        _httpClient.GetItemAsync(1, Arg.Any<CancellationToken>())
                   .Returns(new HackerNewsItemDto(1, "Story", "http://a.com", "user", 1570888981L, 100, 0));

        var service = CreateService();
        await service.GetBestStoriesAsync(1);
        await service.GetBestStoriesAsync(1);

        // IDs are fetched every time (no ID caching)
        await _httpClient.Received(2).GetBestStoryIdsAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetBestStoriesAsync_ConvertsUnixTimeToIso8601()
    {
        SetupColdCache(1);
        _httpClient.GetItemAsync(1, Arg.Any<CancellationToken>())
                   .Returns(new HackerNewsItemDto(1, "Story", "http://a.com", "user", 1570888981L, 100, 0));

        var result = await CreateService().GetBestStoriesAsync(1);

        Assert.Equal("2019-10-12T14:03:01+00:00", result[0].Time);
    }
}
