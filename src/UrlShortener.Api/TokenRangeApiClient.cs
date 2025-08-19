using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using UrlShortener.Api.Domain;

namespace UrlShortener.Api;

public class TokenRangeApiClient(IHttpClientFactory httpClientFactory) : ITokenRangeApiClient
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient(name: "TokenRangeService");

    private static readonly AsyncRetryPolicy<HttpResponseMessage> RetryPolicy = HttpPolicyExtensions.HandleTransientHttpError()
                                                                                                    .WaitAndRetryAsync(3, sleepDurationProvider: retryAttempt =>
                                                                                                        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));


    public async Task<TokenRange?> AssignRangeAsync(string machineKey, CancellationToken cancellationToken)
    {
        HttpResponseMessage? response = await RetryPolicy.ExecuteAsync(() => _httpClient.PostAsJsonAsync(requestUri: "assign", new { Key = machineKey }, cancellationToken));

        if (!response.IsSuccessStatusCode)
            throw new Exception("Failed to assign new token range");

        var range = await response.Content.ReadFromJsonAsync<TokenRange>(cancellationToken: cancellationToken);

        return range;
    }
}