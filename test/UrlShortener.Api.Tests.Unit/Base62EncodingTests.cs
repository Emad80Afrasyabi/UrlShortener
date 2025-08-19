using UrlShortener.Api.Domain;

namespace UrlShortener.Api.Tests;

public class Base62EncodingTests
{
    [Theory]
    [InlineData(data: [0, "0"])]
    [InlineData(data: [1, "1"])]
    [InlineData(data: [20, "K"])]
    [InlineData(data: [1000, "G8"])]
    [InlineData(data: [61, "z"])]
    [InlineData(data: [987654321, "14q60P"])]
    public void Should_encode_number_to_base62(long number, string expected)
    {
        number.EncodeToBase62().Should().Be(expected);
    }
}