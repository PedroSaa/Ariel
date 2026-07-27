using DocFlow.Application.Common.Interfaces;
using DocFlow.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;
using FluentAssertions;
using System.Net;

namespace DocFlow.Infrastructure.Tests.Services;

public class CurrentUserServiceTests
{
    [Fact]
    public void IpAddress_WhenRemoteIpAddressSet_ReturnsIpString()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.1");
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        var sut = new CurrentUserService(httpContextAccessorMock.Object);

        // Act
        var ip = sut.IpAddress;

        // Assert
        ip.Should().Be("10.0.0.1");
    }

    [Fact]
    public void IpAddress_WhenRemoteIpAddressNull_ReturnsUnknown()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = null;
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        var sut = new CurrentUserService(httpContextAccessorMock.Object);

        // Act
        var ip = sut.IpAddress;

        // Assert
        ip.Should().Be("unknown");
    }

    [Fact]
    public void IpAddress_WhenHttpContextNull_ReturnsUnknown()
    {
        // Arrange
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        var sut = new CurrentUserService(httpContextAccessorMock.Object);

        // Act
        var ip = sut.IpAddress;

        // Assert
        ip.Should().Be("unknown");
    }
}
