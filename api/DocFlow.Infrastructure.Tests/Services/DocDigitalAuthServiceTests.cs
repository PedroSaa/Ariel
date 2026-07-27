using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class DocDigitalAuthServiceTests
{
    private readonly DocDigitalAuthService _authService;
    private readonly Mock<ILogger<DocDigitalAuthService>> _loggerMock;

    public DocDigitalAuthServiceTests()
    {
        _loggerMock = new Mock<ILogger<DocDigitalAuthService>>();
        _authService = new DocDigitalAuthService(_loggerMock.Object);
    }

    [Fact]
    public async Task ObtenerToken_ShouldReturnNonEmptyToken()
    {
        var token = await _authService.ObtenerTokenAsync();
        token.Should().NotBeNullOrEmpty();
        token.Should().StartWith("stub-docdigital-token-");
    }

    [Fact]
    public async Task ObtenerToken_ShouldReturnSameToken_WhenCalledRepeatedlyWithinCacheWindow()
    {
        var token1 = await _authService.ObtenerTokenAsync();
        var token2 = await _authService.ObtenerTokenAsync();
        var token3 = await _authService.ObtenerTokenAsync();

        token1.Should().Be(token2);
        token2.Should().Be(token3);
    }

    [Fact]
    public async Task ObtenerToken_ShouldNotThrow_OnConcurrentCalls()
    {
        // Warm up the cache first so concurrent calls hit a populated cache
        await _authService.ObtenerTokenAsync();

        var tasks = Enumerable.Range(0, 10)
            .Select(_ => Task.Run(() => _authService.ObtenerTokenAsync()));

        var results = await Task.WhenAll(tasks);

        results.Should().AllSatisfy(t => t.Should().NotBeNullOrEmpty());
        results.Distinct().Should().HaveCount(1, "token cache should serve same token");
    }

    [Fact]
    public async Task ObtenerToken_ShouldSupportCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var token = await _authService.ObtenerTokenAsync(cts.Token);
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ObtenerToken_AlreadyCancelled_ShouldStillReturnToken_StubIgnoresCancellation()
    {
        // Stub returns token regardless — cancellation would matter for real HTTP calls
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var token = await _authService.ObtenerTokenAsync(cts.Token);
        token.Should().NotBeNullOrEmpty();
    }
}
