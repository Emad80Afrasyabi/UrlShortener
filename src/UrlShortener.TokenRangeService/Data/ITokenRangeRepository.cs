namespace UrlShortener.TokenRangeService.Data;

public interface ITokenRangeRepository
{
    Task<TokenRange> AssignRangeAsync(string machineIdentifier, int rangeSize);
}

