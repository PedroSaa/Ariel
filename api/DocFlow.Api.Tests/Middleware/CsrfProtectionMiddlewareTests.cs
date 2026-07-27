using DocFlow.Api.Middleware;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace DocFlow.Api.Tests.Middleware;

public class CsrfProtectionMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WithNonGetAndNoCustomHeader_Returns400()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Headers["Content-Type"] = "application/json";
        var middleware = new CsrfProtectionMiddleware(_ => Task.CompletedTask);

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        httpContext.Response.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task InvokeAsync_WithNonGetAndXRequestedWith_Proceeds()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";
        var wasCalled = false;
        var middleware = new CsrfProtectionMiddleware(ctx =>
        {
            wasCalled = true;
            return Task.CompletedTask;
        });

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        wasCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_WithNonGetAndXCsrfToken_Proceeds()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Headers["Cookie"] = "XSRF-TOKEN=some-token";
        httpContext.Request.Headers["X-CSRF-TOKEN"] = "some-token";
        var wasCalled = false;
        var middleware = new CsrfProtectionMiddleware(ctx =>
        {
            wasCalled = true;
            return Task.CompletedTask;
        });

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        wasCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_WithGetRequest_ProceedsWithoutHeader()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "GET";
        var wasCalled = false;
        var middleware = new CsrfProtectionMiddleware(ctx =>
        {
            wasCalled = true;
            return Task.CompletedTask;
        });

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        wasCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_WithClaveUnicaCallback_ProceedsWithoutHeader()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Path = "/api/auth/claveunica/callback";
        httpContext.Request.Headers["Content-Type"] = "application/json";
        var wasCalled = false;
        var middleware = new CsrfProtectionMiddleware(ctx =>
        {
            wasCalled = true;
            return Task.CompletedTask;
        });

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        wasCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_WithLoginEndpoint_ProceedsWithoutHeader()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Path = "/api/auth/login";
        httpContext.Request.Headers["Content-Type"] = "application/json";
        var wasCalled = false;
        var middleware = new CsrfProtectionMiddleware(ctx =>
        {
            wasCalled = true;
            return Task.CompletedTask;
        });

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        wasCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_WithRefreshEndpoint_ProceedsWithoutHeader()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Path = "/api/auth/refresh";
        httpContext.Request.Headers["Content-Type"] = "application/json";
        var wasCalled = false;
        var middleware = new CsrfProtectionMiddleware(ctx =>
        {
            wasCalled = true;
            return Task.CompletedTask;
        });

        // Act
        await middleware.InvokeAsync(httpContext);

        // Assert
        wasCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(200);
    }
}
