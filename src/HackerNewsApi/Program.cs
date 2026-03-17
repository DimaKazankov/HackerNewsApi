using System.Text.Json;
using System.Text.Json.Serialization;
using HackerNewsApi.Application.Configuration;
using HackerNewsApi.Application.Interfaces;
using HackerNewsApi.Endpoints;
using HackerNewsApi.Infrastructure.Cache;
using HackerNewsApi.Infrastructure.HttpClient;
using HackerNewsApi.Infrastructure.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<HackerNewsConfig>(builder.Configuration.GetSection("HackerNews"));

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IStoryCache, MemoryStoryCache>();

builder.Services.AddHttpClient<IHackerNewsHttpClient, HackerNewsHttpClient>();
builder.Services.AddSingleton<IHackerNewsService, HackerNewsService>();

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.MapStoriesEndpoints();

app.MapOpenApi();
app.MapScalarApiReference();

app.Run();

namespace HackerNewsApi
{
    public partial class Program;
}
