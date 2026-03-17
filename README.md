# Hacker News Best Stories API

ASP.NET Core API that returns the first `n` Hacker News best stories, sorted by score (descending).

## Run

Requirements:
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

From `src_real/`:

```bash
dotnet run --project HackerNewsApi/HackerNewsApi.csproj
```

API base URL: `http://localhost:5197`

Endpoint:

```text
GET /api/v1/stories/best?n={count}
```

Example:

```bash
curl "http://localhost:5197/api/v1/stories/best?n=5"
```

Run tests:

```bash
dotnet test HackerNewsApi.slnx
```

## Swagger / OpenAPI

- OpenAPI JSON: `http://localhost:5197/openapi/v1.json`
- Interactive API docs (Scalar UI): `http://localhost:5197/scalar/v1`

## Assumptions

- The Hacker News `beststories` endpoint order is trusted; the API takes the first `n` IDs, then sorts those stories by score.
- `commentCount` maps to Hacker News `descendants`.
- Missing Hacker News fields are returned as empty string (`title`, `uri`, `postedBy`) or `0` (`commentCount`).
- Cache is in-memory (`IMemoryCache`), suitable for single-instance deployments.

## Configuration

`HackerNewsApi/appsettings.json`:

- `HackerNews:BaseUrl` (default: `https://hacker-news.firebaseio.com/v0`)
- `HackerNews:StoryCacheTtlSeconds` (default: `600`)
- `HackerNews:MaxStories` (default: `500`)

## Enhancements (if more time)

- Add distributed cache (Redis) for multi-instance deployments.
- Add resilience policies (timeout, retry with backoff, circuit breaker).
- Add per-key request de-duplication and concurrency limits to reduce upstream load during cache warm-up.
- Add endpoint rate limiting and basic observability (structured logs/metrics).
