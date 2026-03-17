using System.Net;
using System.Net.Http.Json;
using HackerNewsApi.Application.Interfaces;
using HackerNewsApi.Application.Models;
using HackerNewsApi.Infrastructure.HttpClient;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace HackerNewsApi.Tests.Integration;

public class StoriesEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClientWithFakeHn(IHackerNewsHttpClient fakeClient)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var existing = services.SingleOrDefault(d => d.ServiceType == typeof(IHackerNewsHttpClient));
                if (existing is not null) services.Remove(existing);
                services.AddSingleton(fakeClient);
            });
        }).CreateClient();
    }

    [Fact]
    public async Task GetBestStories_ReturnsSortedStoriesWithCorrectShape()
    {
        var fakeClient = Substitute.For<IHackerNewsHttpClient>();
        fakeClient.GetBestStoryIdsAsync(Arg.Any<CancellationToken>())
                  .Returns([1, 2, 3]);
        fakeClient.GetItemAsync(1, Arg.Any<CancellationToken>())
                  .Returns(new HackerNewsItemDto(1, "A uBlock Origin update was rejected from the Chrome Web Store",
                      "https://github.com/uBlockOrigin/uBlock-issues/issues/745", "ismaildonmez",
                      1570888981L, 1716, 572));
        fakeClient.GetItemAsync(2, Arg.Any<CancellationToken>())
                  .Returns(new HackerNewsItemDto(2, "Second Story", "https://example.com", "user2",
                      1570888982L, 800, 100));
        fakeClient.GetItemAsync(3, Arg.Any<CancellationToken>())
                  .Returns(new HackerNewsItemDto(3, "Third Story", "https://example.org", "user3",
                      1570888983L, 300, 50));

        var client = CreateClientWithFakeHn(fakeClient);
        var response = await client.GetAsync("/api/v1/stories/best?n=3");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var stories = await response.Content.ReadFromJsonAsync<StoryResponse[]>();
        Assert.NotNull(stories);
        Assert.Equal(3, stories.Length);

        // Sorted by score descending
        Assert.Equal(1716, stories[0].Score);
        Assert.Equal(800, stories[1].Score);
        Assert.Equal(300, stories[2].Score);

        // Shape matches spec
        Assert.Equal("A uBlock Origin update was rejected from the Chrome Web Store", stories[0].Title);
        Assert.Equal("https://github.com/uBlockOrigin/uBlock-issues/issues/745", stories[0].Uri);
        Assert.Equal("ismaildonmez", stories[0].PostedBy);
        Assert.Equal("2019-10-12T14:03:01+00:00", stories[0].Time);
        Assert.Equal(572, stories[0].CommentCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(501)]
    public async Task GetBestStories_WithInvalidN_ReturnsBadRequest(int n)
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync($"/api/v1/stories/best?n={n}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetBestStories_WithMissingN_ReturnsBadRequest()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1/stories/best");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
