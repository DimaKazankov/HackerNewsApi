using System.Net.Http.Json;
using HackerNewsApi.Application.Configuration;
using HackerNewsApi.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace HackerNewsApi.Infrastructure.HttpClient;

public sealed class HackerNewsHttpClient(
    System.Net.Http.HttpClient httpClient,
    IOptions<HackerNewsConfig> options) : IHackerNewsHttpClient
{
    private readonly string _baseUrl = options.Value.BaseUrl.TrimEnd('/');

    public async Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default)
    {
        var ids = await httpClient.GetFromJsonAsync<int[]>(
            $"{_baseUrl}/beststories.json", cancellationToken);
        return ids ?? [];
    }

    public async Task<HackerNewsItemDto?> GetItemAsync(int id, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<HackerNewsItemDto>(
            $"{_baseUrl}/item/{id}.json", cancellationToken);
    }
}
