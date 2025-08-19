using UrlShortener.Api.Urls;

namespace UrlShortener.Api.Data;

public interface IUrlDataStore
{
    Task AddAsync(ShortenedUrl shortened, CancellationToken cancellationToken);
    Task<ShortenedUrl?> GetByShortUrlAsync(string shortUrl, CancellationToken cancellationToken);
}