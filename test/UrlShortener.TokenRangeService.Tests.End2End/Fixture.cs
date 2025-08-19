using Microsoft.AspNetCore.Mvc.Testing;
using System.Data;
using System.Text.RegularExpressions;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.Data.SqlClient;
using TimeSpan = System.TimeSpan;

namespace UrlShortener.TokenRangeService.Tests.E2E;

public class Fixture : WebApplicationFactory<ITokenRangeAssemblyMarker>, IAsyncLifetime
{
    private readonly IContainer _sqlServerContainer;
    private string ConnectionString => $"Server=localhost,{_sqlServerContainer.GetMappedPublicPort(1433)};Database=master;User Id=sa;Password={SaPassword};TrustServerCertificate=True;Encrypt=False;Connection Timeout=30;";
    private const string SaPassword = "Password123!";

    public Fixture()
    {
        _sqlServerContainer = new ContainerBuilder().WithImage("mcr.microsoft.com/mssql/server:2022-latest")
                                                    .WithEnvironment(name: "ACCEPT_EULA", "Y")
                                                    .WithEnvironment(name: "MSSQL_SA_PASSWORD", SaPassword)
                                                    .WithEnvironment(name: "MSSQL_PID", "Developer")
                                                    .WithPortBinding(1433, assignRandomHostPort: true)
                                                    .WithWaitStrategy(Wait.ForUnixContainer()
                                                    .UntilPortIsAvailable(1433))
                                                    .Build();
        //tests
    }

    public async Task InitializeAsync()
    {
        await _sqlServerContainer.StartAsync();

        // Wait a bit more for SQL Server to be fully ready
        await Task.Delay(5000);

        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", ConnectionString);

        await InitializeSqlObjectsAsync();
    }

    private async Task InitializeSqlObjectsAsync()
    {
        string script = await File.ReadAllTextAsync("TokenRangeSchema.sql");

        // Split on GO batch separators
        List<string> batches = Regex.Split(input: script, pattern: @"^GO\s*$", options: RegexOptions.Multiline | RegexOptions.IgnoreCase)
                                           .Select(s => s.Trim())
                                           .Where(s => !string.IsNullOrWhiteSpace(s))
                                           .ToList();

        // Retry connection with exponential backoff
        const int maxRetries = 5;
        var retryCount = 0;

        while (retryCount < maxRetries)
        {
            try
            {
                await using var connection = new SqlConnection(ConnectionString);
                await connection.OpenAsync();

                foreach (string batch in batches)
                {
                    await using var command = new SqlCommand(batch, connection);
                    command.CommandType = CommandType.Text;
                    await command.ExecuteNonQueryAsync();
                }

                break; // Success, exit retry loop
            }
            catch (SqlException) when (retryCount < maxRetries - 1)
            {
                retryCount++;
                TimeSpan delay = TimeSpan.FromSeconds(Math.Pow(2, retryCount)); // Exponential backoff
                await Task.Delay(delay);
            }
        }
    }

    public new async Task DisposeAsync()
    {
        await _sqlServerContainer.StopAsync();
        await base.DisposeAsync();
    }
}