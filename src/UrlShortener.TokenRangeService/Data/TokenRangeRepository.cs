using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;

namespace UrlShortener.TokenRangeService.Data;

public class TokenRangeRepository(string connectionString) : ITokenRangeRepository
{
    public async Task<TokenRange> AssignRangeAsync(string machineIdentifier, int rangeSize)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using DbTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            // Get the maximum end value with proper locking
            const string getMaxSql = $"""
                SELECT ISNULL(MAX([End]), 0) FROM [TokenRange].[TokenRanges] WITH (UPDLOCK, SERIALIZABLE)
                """;
            var maxEnd = await connection.QuerySingleAsync<long>(getMaxSql, transaction: transaction);

            // Calculate the new range
            long start = maxEnd + 1;
            long end = start + rangeSize - 1;

            // Insert the new range
            const string insertSql = $"""
                INSERT INTO [TokenRange].[TokenRanges] ([MachineIdentifier], [Start], [End], [CreatedOn])
                VALUES (@MachineIdentifier, @Start, @End, @CreatedOn);
                SELECT CAST(SCOPE_IDENTITY() as int);
                """;

            var id = await connection.QuerySingleAsync<int>(insertSql, param: new
            {
                MachineIdentifier = machineIdentifier,
                Start = start,
                End = end,
                CreatedOn = DateTimeOffset.UtcNow
            }, transaction: transaction);

            await transaction.CommitAsync();

            return new TokenRange
            {
                Id = id,
                MachineIdentifier = machineIdentifier,
                Start = start,
                End = end,
                CreatedOn = DateTimeOffset.UtcNow
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

