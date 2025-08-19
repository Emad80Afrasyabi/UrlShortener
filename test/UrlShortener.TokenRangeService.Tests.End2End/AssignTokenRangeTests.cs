using System.Collections.Concurrent;
using System.Net.Http.Json;
using FluentAssertions;

namespace UrlShortener.TokenRangeService.Tests.E2E;

public class AssignTokenRangeTests(Fixture fixture) : IClassFixture<Fixture>
{
    private readonly HttpClient _client = fixture.CreateClient();


    [Fact]
    public async Task Should_return_range_when_requested()
    {
        HttpResponseMessage requestResponse = await _client.PostAsJsonAsync(requestUri: "/assign", new AssignTokenRangeRequest(Key: "tests"));

        requestResponse.Should().BeSuccessful();
        var tokenRange = await requestResponse.Content.ReadFromJsonAsync<TokenRangeResponse>();
        tokenRange!.Start.Should().BeGreaterThan(expected: 0);
        tokenRange.End.Should().BeGreaterThan(tokenRange.Start);
    }
    
    [Fact]
    public async Task Should_not_repeat_range_when_requested()
    {
        HttpResponseMessage requestResponse1 = await _client.PostAsJsonAsync(requestUri: "/assign", new AssignTokenRangeRequest(Key: "tests"));
        HttpResponseMessage requestResponse2 = await _client.PostAsJsonAsync(requestUri: "/assign", new AssignTokenRangeRequest(Key: "tests"));
        
        requestResponse1.Should().BeSuccessful();
        requestResponse2.Should().BeSuccessful();
        var tokenRange1 = await requestResponse1.Content.ReadFromJsonAsync<TokenRangeResponse>();
        var tokenRange2 = await requestResponse2.Content.ReadFromJsonAsync<TokenRangeResponse>();
        tokenRange2!.Start.Should().BeGreaterThan(tokenRange1!.End);
    }

    [Fact]
    public async Task Should_not_repeat_range_on_multiple_requests()
    {
        ConcurrentBag<TokenRangeResponse> ranges = [];
        await Parallel.ForEachAsync(Enumerable.Range(1, 100), body: async (number, cancellationToken) =>
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(requestUri: "/assign", new AssignTokenRangeRequest(Key: number.ToString()), cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var range = await response.Content.ReadFromJsonAsync<TokenRangeResponse>(cancellationToken: cancellationToken);
                ranges.Add(range!);
            }
        });

        ranges.Should().OnlyHaveUniqueItems(predicate: tokenRangeResponse => tokenRangeResponse.Start);
        ranges.Should().OnlyHaveUniqueItems(predicate: tokenRangeResponse => tokenRangeResponse.End);
    }
}


