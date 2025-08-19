using Microsoft.Extensions.Time.Testing;
using UrlShortener.Api.Domain;
using UrlShortener.Api.Domain.ResultPattern;
using UrlShortener.Api.Tests.TestDoubles;
using UrlShortener.Api.Urls.Add;

namespace UrlShortener.Api.Tests.Urls;

public class AddUrlTests
{
    private readonly AddUrlHandler _handler;
    private readonly InMemoryUrlDataStore _urlDataStore = new();
    private readonly FakeTimeProvider _timeProvider;

    public AddUrlTests()
    {
        var tokenProvider = new TokenProvider();
        tokenProvider.AssignRange(1, 5);
        var shortUrlGenerator = new ShortUrlGenerator(tokenProvider);
        _timeProvider = new FakeTimeProvider();
        _handler = new AddUrlHandler(shortUrlGenerator, _urlDataStore, _timeProvider);
    }

    [Fact]
    public async Task Should_return_shortened_url()
    {
        AddUrlRequest request = CreateAddUrlRequest();

        Result<AddUrlResponse> response = await _handler.HandleAsync(request, CancellationToken.None);

        response.Succeeded.Should().BeTrue();
        response.Value!.ShortUrl.Should().NotBeEmpty();
        response.Value!.ShortUrl.Should().Be(expected: "1");
    }

    [Fact]
    public async Task Should_save_short_url()
    {
        AddUrlRequest request = CreateAddUrlRequest();

        Result<AddUrlResponse> response = await _handler.HandleAsync(request, CancellationToken.None);

        response.Succeeded.Should().BeTrue();
        _urlDataStore.Should().ContainKey(response.Value!.ShortUrl);
    }
    
    [Fact]
    public async Task Should_save_short_url_with_created_by_and_created_on()
    {
        AddUrlRequest request = CreateAddUrlRequest();

        Result<AddUrlResponse> response = await _handler.HandleAsync(request, CancellationToken.None);

        response.Succeeded.Should().BeTrue();
        _urlDataStore.Should().ContainKey(response.Value!.ShortUrl);
        _urlDataStore[response.Value!.ShortUrl].CreatedBy.Should().Be(request.CreatedBy);
        _urlDataStore[response.Value!.ShortUrl].CreatedOn.Should().Be(expected: _timeProvider.GetUtcNow());
    }

    [Fact]
    public async Task Should_return_error_if_created_by_is_empty()
    {
        AddUrlRequest request = CreateAddUrlRequest(createdBy: string.Empty);
        
        Result<AddUrlResponse> response = await _handler.HandleAsync(request, CancellationToken.None);

        response.Succeeded.Should().BeFalse();
        response.Error.Code.Should().Be(expected: "missing_value");
    }
    
    [Fact]
    public async Task Should_return_error_if_long_url_is_not_http()
    {
        AddUrlRequest request = CreateAddUrlRequest(createdBy: string.Empty);
        
        Result<AddUrlResponse> response = await _handler.HandleAsync(request, CancellationToken.None);

        response.Succeeded.Should().BeFalse();
        response.Error.Code.Should().Be("missing_value");
    }

    private static AddUrlRequest CreateAddUrlRequest(string createdBy ="gui@guiferreira.me" )
    {
        return new AddUrlRequest(new Uri("https://dometrain.com"), createdBy);
    }
}