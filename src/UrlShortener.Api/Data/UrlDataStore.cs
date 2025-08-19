using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Urls;

namespace UrlShortener.Api.Data;

public class UrlDataStore(UrlShortenerDbContext context) : IUrlDataStore
{
    public async Task AddAsync(ShortenedUrl shortened, CancellationToken cancellationToken)
    {
        context.ShortenedUrls.Add(shortened);
        await context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<ShortenedUrl?> GetByShortUrlAsync(string shortUrl, CancellationToken cancellationToken)
    {
        return await context.ShortenedUrls.FirstOrDefaultAsync(shortenedUrl => shortenedUrl.ShortUrl == shortUrl, cancellationToken);
    }
}

