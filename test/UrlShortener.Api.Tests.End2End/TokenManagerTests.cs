using Microsoft.Extensions.Logging;
using NSubstitute;
using UrlShortener.Api.Domain;

namespace UrlShortener.Api.Tests.E2E;

public class TokenManagerTests
{
    [Fact]
    public async Task Should_call_api_on_start()
    {
        var tokenRangeApiClient = Substitute.For<ITokenRangeApiClient>();
        tokenRangeApiClient.AssignRangeAsync(machineKey: Arg.Any<string>(), CancellationToken.None).Returns(new TokenRange(1, 10));
        var tokenManager = new TokenManager(tokenRangeApiClient,
                                            logger: Substitute.For<ILogger<TokenManager>>(),
                                            tokenProvider: new TokenProvider(),
                                            environmentManager: Substitute.For<IEnvironmentManager>());

        await tokenManager.StartAsync(CancellationToken.None);

        await tokenRangeApiClient.Received().AssignRangeAsync(machineKey: Arg.Any<string>(), CancellationToken.None);
    }

    [Fact]
    public async Task Should_throw_exception_when_no_tokens_assigned()
    {
        var tokenRangeApiClient = Substitute.For<ITokenRangeApiClient>();
        var environmentManager = Substitute.For<IEnvironmentManager>();
        var tokenManager = new TokenManager(tokenRangeApiClient,
                                            logger: Substitute.For<ILogger<TokenManager>>(),
                                            tokenProvider: new TokenProvider(),
                                            environmentManager);

        await tokenManager.StartAsync(CancellationToken.None);

        environmentManager.Received().FatalError();
    }
}