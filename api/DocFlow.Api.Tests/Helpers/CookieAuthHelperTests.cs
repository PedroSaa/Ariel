using DocFlow.Api.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace DocFlow.Api.Tests.Helpers;

public class CookieAuthHelperTests
{
    [Fact]
    public void SetAccessTokenCookie_Should_SetHttpOnlySecureSameSiteStrictPath()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        var accessToken = "test-jwt-token";

        // Act
        httpContext.Response.SetAccessTokenCookie(accessToken);

        // Assert
        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("access_token=");
        setCookieHeader.Should().Contain("httponly");
        setCookieHeader.Should().Contain("secure");
        setCookieHeader.Should().Contain("samesite=strict");
        setCookieHeader.Should().Contain("path=/");
    }

    [Fact]
    public void SetAccessTokenCookie_Should_HaveMaxAgeOfEightHours()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        var accessToken = "test-jwt-token";

        // Act
        httpContext.Response.SetAccessTokenCookie(accessToken);

        // Assert
        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("max-age=28800");
    }

    [Fact]
    public void ClearAccessTokenCookie_Should_SetPastExpiry()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();

        // Act
        httpContext.Response.ClearAccessTokenCookie();

        // Assert
        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("access_token=");
        setCookieHeader.Should().Contain("expires=");
        setCookieHeader.Should().Contain("httponly");
        setCookieHeader.Should().Contain("secure");
        setCookieHeader.Should().Contain("samesite=strict");
    }

    [Fact]
    public void SetAccessTokenCookie_WithSecureFalse_Should_NotIncludeSecure()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();

        // Act
        httpContext.Response.SetAccessTokenCookie("test-token", secure: false);

        // Assert
        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("access_token=");
        setCookieHeader.Should().NotContain("secure");
        setCookieHeader.Should().Contain("httponly");
    }

    [Fact]
    public void SetRefreshTokenCookie_Should_SetHttpOnlySecureSameSiteStrictAuthPathAndMaxAge()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();

        // Act
        httpContext.Response.SetRefreshTokenCookie("refresh-token");

        // Assert
        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("refresh_token=");
        setCookieHeader.Should().Contain("httponly");
        setCookieHeader.Should().Contain("secure");
        setCookieHeader.Should().Contain("samesite=strict");
        setCookieHeader.Should().Contain("path=/api/auth");
        setCookieHeader.Should().Contain("max-age=604800");
    }

    [Fact]
    public void ClearRefreshTokenCookie_Should_SetPastExpiryOnAuthPath()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();

        // Act
        httpContext.Response.ClearRefreshTokenCookie();

        // Assert
        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("refresh_token=");
        setCookieHeader.Should().Contain("expires=");
        setCookieHeader.Should().Contain("httponly");
        setCookieHeader.Should().Contain("secure");
        setCookieHeader.Should().Contain("samesite=strict");
        setCookieHeader.Should().Contain("path=/api/auth");
    }
}
