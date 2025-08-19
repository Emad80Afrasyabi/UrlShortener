namespace UrlShortener.Api.Urls.Add;

public sealed record AddUrlResponse(Uri LongUrl, string ShortUrl);