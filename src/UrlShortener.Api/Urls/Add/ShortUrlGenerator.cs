using UrlShortener.Api.Domain;

namespace UrlShortener.Api.Urls.Add;

public class ShortUrlGenerator(TokenProvider tokenProvider)
{
    public string GenerateUniqueUrl() => tokenProvider.GetToken().EncodeToBase62();
}