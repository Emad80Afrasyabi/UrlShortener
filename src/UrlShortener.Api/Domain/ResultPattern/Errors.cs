namespace UrlShortener.Api.Domain.ResultPattern;

public static class Errors
{
    public static Error MissingCreatedBy => new(Code: "missing_value", Description: "Created by is required");
    public static Error UrlNotFound => new(Code: "url_not_found", Description: "Shortened URL not found");
}