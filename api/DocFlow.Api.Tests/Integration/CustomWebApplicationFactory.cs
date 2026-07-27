using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DocFlow.Api.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set SKIP_MIGRATION env var before the host builds (Program.cs uses Environment.GetEnvironmentVariable)
        Environment.SetEnvironmentVariable("SKIP_MIGRATION", "true");

        builder.UseEnvironment("Development");

        // Use InMemory database for testing (DependencyInjection.cs checks this flag)
        builder.UseSetting("Database:UseInMemory", "true");

        // Set test JWT config
        builder.UseSetting("Jwt:Secret", "TestSecretKey_AtLeast32CharactersLong!!");
        builder.UseSetting("Jwt:Issuer", "DocFlowTest");
        builder.UseSetting("Jwt:Audience", "DocFlowTestAudience");
    }
}
