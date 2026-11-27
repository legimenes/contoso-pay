using Microsoft.Extensions.DependencyInjection;

namespace Gateway.Tests;

public abstract class BaseIntegrationTest : IClassFixture<TestingWebApplicationFactory>
{
    private readonly IServiceScope _serviceScope;
    //protected readonly ApplicationDbContext DbContext;

    protected BaseIntegrationTest(TestingWebApplicationFactory factory)
    {
        _serviceScope = factory.Services.CreateScope();

        //DbContext = _serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }
}