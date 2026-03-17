namespace HackerNewsApi.Application.Models;

public sealed record StoryResponse(
    string Title,
    string Uri,
    string PostedBy,
    string Time,
    int Score,
    int CommentCount
);
