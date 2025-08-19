using UrlShortener.Api.Data;
using UrlShortener.Api.Domain.ResultPattern;

namespace UrlShortener.Api.Urls.Get;

public class GetUrlHandler(IUrlDataStore dataStore)
{
    public async Task<Result<ShortenedUrl>> HandleAsync(string shortUrl, CancellationToken cancellationToken)
    {
        ShortenedUrl? shortenedUrl = await dataStore.GetByShortUrlAsync(shortUrl, cancellationToken);

        if (shortenedUrl == null)
            return Errors.UrlNotFound;

        return shortenedUrl;
    }
}

