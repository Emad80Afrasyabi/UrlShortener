using UrlShortener.Api.Data;
using UrlShortener.Api.Urls;

namespace UrlShortener.Api.Tests.TestDoubles;

public class InMemoryUrlDataStore : Dictionary<string, ShortenedUrl>, IUrlDataStore
{
    public Task AddAsync(ShortenedUrl shortened, CancellationToken cancellationToken)
    {
        Add(shortened.ShortUrl, shortened);
        return Task.CompletedTask;
    }

    public Task<ShortenedUrl?> GetByShortUrlAsync(string shortUrl, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}