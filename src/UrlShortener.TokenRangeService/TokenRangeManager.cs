using UrlShortener.TokenRangeService.Data;

namespace UrlShortener.TokenRangeService;

internal class TokenRangeManager(ITokenRangeRepository repository)
{
    private const int DefaultRangeSize = 1000;

    public async Task<TokenRangeResponse> AssignRangeAsync(string machineIdentifier)
    {
        TokenRange tokenRange = await repository.AssignRangeAsync(machineIdentifier, DefaultRangeSize);
        return new TokenRangeResponse(tokenRange.Start, tokenRange.End);
    }
}