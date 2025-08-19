using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using UrlShortener.Api.Data;
using UrlShortener.Api.Tests.E2E.Extensions;
using UrlShortener.Api.Tests.E2E.TestDoubles;

namespace UrlShortener.Api.Tests.E2E;

public class ApiFixture : WebApplicationFactory<IApiAssemblyMarker>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(serviceCollection =>
            {
                serviceCollection.Remove<IUrlDataStore>();
                serviceCollection.AddSingleton<IUrlDataStore>(new InMemoryUrlDataStore());
                
                serviceCollection.Remove<ITokenRangeApiClient>();
                serviceCollection.AddSingleton<ITokenRangeApiClient, FakeTokenRangeApiClient>();
            }
        );
        
        base.ConfigureWebHost(builder);
    }
}