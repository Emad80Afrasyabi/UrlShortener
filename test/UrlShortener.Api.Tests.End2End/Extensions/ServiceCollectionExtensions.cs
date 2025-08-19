using Microsoft.Extensions.DependencyInjection;

namespace UrlShortener.Api.Tests.E2E.Extensions;

public static class ServiceCollectionExtensions
{
    public static void Remove<T>(this IServiceCollection services)
    {
        ServiceDescriptor? descriptor = services.SingleOrDefault(serviceDescriptor => serviceDescriptor.ServiceType == typeof(T)); if (descriptor != null) services.Remove(descriptor);
    }
}