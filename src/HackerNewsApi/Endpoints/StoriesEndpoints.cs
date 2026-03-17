using HackerNewsApi.Application.Configuration;
using HackerNewsApi.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace HackerNewsApi.Endpoints;

public static class StoriesEndpoints
{
    public static void MapStoriesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/stories/best", async (
            int? n,
            IHackerNewsService service,
            IOptions<HackerNewsConfig> options,
            CancellationToken cancellationToken) =>
        {
            if (n is null or < 1)
                return Results.BadRequest("n must be greater than 0");

            var maxStories = options.Value.MaxStories;
            if (n > maxStories)
                return Results.BadRequest($"n must not exceed {maxStories}");

            var stories = await service.GetBestStoriesAsync(n.Value, cancellationToken);
            return Results.Ok(stories);
        });
    }
}
