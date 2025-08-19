using UrlShortener.Api;
using UrlShortener.Api.Data;
using UrlShortener.Api.Domain.ResultPattern;
using UrlShortener.Api.Extensions;
using UrlShortener.Api.Urls;
using UrlShortener.Api.Urls.Add;
using UrlShortener.Api.Urls.Get;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(TimeProvider.System).AddSingleton<IEnvironmentManager, EnvironmentManager>();

builder.Services.AddUrlFeature(builder.Configuration);

builder.Services.AddHttpClient(name: "TokenRangeService", configureClient: client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["TokenRangeService:Endpoint"]!);
    });

builder.Services.AddSingleton<ITokenRangeApiClient, TokenRangeApiClient>();
builder.Services.AddHostedService<TokenManager>();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.MapGet(pattern: "/", () => "URL Shortener API");

app.MapGet(pattern: "/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

app.MapPost(pattern: "/api/urls", async (AddUrlHandler handler, AddUrlRequest request, CancellationToken cancellationToken) =>
    {
        AddUrlRequest requestWithUser = request with
        {
            CreatedBy = "pfs.service"
        };

        Result<AddUrlResponse> result = await handler.HandleAsync(requestWithUser, cancellationToken);

        return !result.Succeeded ? Results.BadRequest(result.Error) : Results.Created(uri: $"/api/urls/{result.Value!.ShortUrl}", result.Value);
    });

app.MapGet(pattern: "/api/urls/{shortUrl}", async (GetUrlHandler handler, string shortUrl, CancellationToken cancellationToken) =>
    {
        Result<ShortenedUrl> result = await handler.HandleAsync(shortUrl, cancellationToken);

        if (!result.Succeeded)
            return Results.NotFound(result.Error);

        return Results.Ok(new
        {
            longUrl = result.Value!.LongUrl,
            shortUrl = result.Value.ShortUrl,
            createdBy = result.Value.CreatedBy,
            createdOn = result.Value.CreatedOn
        });
    });

app.MapGet(pattern: "/{shortUrl}", async (GetUrlHandler handler, string shortUrl, CancellationToken cancellationToken) =>
    {
        Result<ShortenedUrl> result = await handler.HandleAsync(shortUrl, cancellationToken);

        return !result.Succeeded ? Results.NotFound(result.Error) : Results.Redirect(result.Value!.LongUrl);
    });

app.Run();

