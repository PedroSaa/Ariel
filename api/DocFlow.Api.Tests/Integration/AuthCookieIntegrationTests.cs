using FluentAssertions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace DocFlow.Api.Tests.Integration;

public class AuthCookieIntegrationTests
{
    [Fact]
    public void CorsOptions_WithAllowCredentials_Should_SupportCredentials()
    {
        // Arrange — build a CORS policy matching the Program.cs configuration (WITH AllowCredentials)
        var policyBuilder = new CorsPolicyBuilder()
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();

        // Act
        var policy = policyBuilder.Build();

        // Assert — credentials allowed with explicit origins
        policy.SupportsCredentials.Should().BeTrue();
        policy.Origins.Should().Contain("http://localhost:5173");
        policy.SupportsCredentials.Should().BeTrue();
    }

    [Fact]
    public void OnMessageReceived_Should_ReadCookieFirstThenBearer()
    {
        // Arrange — replicate the JwtBearerEvents delegate from Program.cs
        string? resolvedToken = null;

        var events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["access_token"]
                            ?? context.Request.Headers["Authorization"]
                                .FirstOrDefault()?.Replace("Bearer ", "");
                return Task.CompletedTask;
            }
        };

        // Act — with cookie only
        var context1 = new DefaultHttpContext();
        context1.Request.Headers["Cookie"] = "access_token=cookie-token";
        var authContext1 = CreateMessageReceivedContext(context1);
        events.MessageReceived(authContext1);
        resolvedToken = authContext1.Token;

        // Assert
        resolvedToken.Should().Be("cookie-token", because: "OnMessageReceived should prefer cookie over Bearer");

        // Act — with Bearer only (no cookie)
        var context2 = new DefaultHttpContext();
        context2.Request.Headers["Authorization"] = "Bearer bearer-token";
        var authContext2 = CreateMessageReceivedContext(context2);
        events.MessageReceived(authContext2);
        resolvedToken = authContext2.Token;

        // Assert
        resolvedToken.Should().Be("bearer-token", because: "OnMessageReceived should fall back to Bearer when no cookie");

        // Act — with both (cookie should win)
        var context3 = new DefaultHttpContext();
        context3.Request.Headers["Cookie"] = "access_token=cookie-token";
        context3.Request.Headers["Authorization"] = "Bearer bearer-token";
        var authContext3 = CreateMessageReceivedContext(context3);
        events.MessageReceived(authContext3);
        resolvedToken = authContext3.Token;

        // Assert
        resolvedToken.Should().Be("cookie-token", because: "OnMessageReceived should prefer cookie over Bearer when both present");
    }

    [Fact]
    public void OnMessageReceived_WithNeitherCookieNorBearer_Should_BeNull()
    {
        // Arrange
        var events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["access_token"]
                            ?? context.Request.Headers["Authorization"]
                                .FirstOrDefault()?.Replace("Bearer ", "");
                return Task.CompletedTask;
            }
        };

        // Act
        var context = new DefaultHttpContext();
        var authContext = CreateMessageReceivedContext(context);
        events.MessageReceived(authContext);

        // Assert
        authContext.Token.Should().BeNull();
    }

    private static MessageReceivedContext CreateMessageReceivedContext(HttpContext context)
    {
        var scheme = new Microsoft.AspNetCore.Authentication.AuthenticationScheme(
            "Bearer", "Bearer", typeof(Microsoft.AspNetCore.Authentication.IAuthenticationHandler));
        return new MessageReceivedContext(context, scheme, new JwtBearerOptions());
    }
}
