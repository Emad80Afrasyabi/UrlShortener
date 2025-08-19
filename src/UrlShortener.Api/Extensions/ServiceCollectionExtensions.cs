using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Domain;
using UrlShortener.Api.Urls.Add;
using UrlShortener.Api.Urls.Get;

namespace UrlShortener.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUrlFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AddUrlHandler>();
        services.AddScoped<GetUrlHandler>();
        services.AddSingleton<TokenProvider>();
        services.AddScoped<ShortUrlGenerator>();

        // Add Entity Framework
        services.AddDbContext<UrlShortenerDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUrlDataStore, UrlDataStore>();

        return services;
    }
}
