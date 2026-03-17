namespace HackerNewsApi.Application.Configuration;

public class HackerNewsConfig
{
    public required string BaseUrl { get; set; }
    public int StoryCacheTtlSeconds { get; set; } = 600;
    public int MaxStories { get; set; } = 500;
}
