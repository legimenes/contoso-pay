using Gateway.API.Configurations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Testcontainers.MongoDb;
using Testcontainers.PostgreSql;

namespace Gateway.Tests;

public sealed class TestingWebApplicationFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MongoDbContainer _mongoDbContainer = new MongoDbBuilder("mongo:8")
        .WithUsername("appuser")
        .WithPassword("passAtword")
        .Build();

    private static readonly PostgreSqlContainer _postgreSqlContainer = new PostgreSqlBuilder("postgres:18-alpine")
        .WithDatabase("contoso")
        .WithUsername("postgres")
        .WithPassword("pass@word1")
        .Build();

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{ConnectionStrings.PostgresName}"] = _postgreSqlContainer.GetConnectionString(),
                [$"ConnectionStrings:{ConnectionStrings.MongoDbName}"] = _mongoDbContainer.GetConnectionString().Replace("/?", "/Contoso?")
            });
        });

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Serilog:WriteTo:1:Name"] = "Debug"
            });
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _mongoDbContainer.StartAsync();
        string mongoDbScriptsDirectory = Path.GetFullPath("../../../../../../scripts/mongodb", AppContext.BaseDirectory);
        List<string> mongoDbScripts = [.. Directory.GetFiles(mongoDbScriptsDirectory).OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)];
        foreach (string script in mongoDbScripts)
        {
            await _mongoDbContainer.ExecScriptAsync(script);
        }

        await _postgreSqlContainer.StartAsync();
        string postgreSqlDbScriptsDirectory = Path.GetFullPath("../../../../../../scripts/postgresql", AppContext.BaseDirectory);
        List<string> postgreSqlDbScripts = [.. Directory.GetFiles(postgreSqlDbScriptsDirectory).OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)];
        foreach (string script in postgreSqlDbScripts)
        {
            await _mongoDbContainer.ExecScriptAsync(script);
        }
    }

    public async new ValueTask DisposeAsync()
    {
        await _postgreSqlContainer.StopAsync();
        await _mongoDbContainer.DisposeAsync();
    }
}