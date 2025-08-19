namespace UrlShortener.Api.Urls.Add;

public sealed record AddUrlRequest(Uri LongUrl, string CreatedBy);