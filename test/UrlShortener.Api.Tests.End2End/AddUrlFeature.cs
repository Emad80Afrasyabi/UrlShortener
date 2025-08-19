using System.Net;
using System.Net.Http.Json;
using UrlShortener.Api.Urls.Add;

namespace UrlShortener.Api.Tests.E2E;

public class AddUrlFeature(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    public async Task Given_long_url_Should_return_short_url()
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync(requestUri: "/api/urls", new AddUrlRequest(new Uri("https://dometrain.com"), CreatedBy: ""));
        
        response.StatusCode.Should().Be(expected: HttpStatusCode.Created);
        var addUrlResponse = await response.Content.ReadFromJsonAsync<AddUrlResponse>();
        addUrlResponse!.ShortUrl.Should().NotBeNull();
    }
}