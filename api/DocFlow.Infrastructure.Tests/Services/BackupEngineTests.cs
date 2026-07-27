using DocFlow.Application.Admin.Respaldos.Interfaces;
using DocFlow.Infrastructure.Configuration;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class BackupEngineTests
{
    private readonly Mock<IProcessRunner> _processRunnerMock = new(MockBehavior.Strict);
    private readonly Mock<ILogger<BackupEngine>> _loggerMock = new();
    private readonly string _tempDir;
    private readonly BackupSettings _settings = new()
    {
        OutputPath = "./Respaldos",
        TimeoutSeconds = 300,
        Provider = "PostgreSQL",
    };

    public BackupEngineTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"DocFlow-BackupTests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _settings.DatabaseName = "DocFlowTest";
        _settings.PgDumpPath = Path.Combine(_tempDir, "pg_dump.exe");
        File.WriteAllText(_settings.PgDumpPath, "stub");
    }

    private BackupEngine CreateEngine() =>
        new(_processRunnerMock.Object, _loggerMock.Object, _settings);

    [Fact]
    public async Task ExecuteAsync_Should_Return_Success_When_Process_Exits_Zero()
    {
        _processRunnerMock
            .Setup(r => r.RunAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProcessResult(0, "dump ok", ""));

        var result = await CreateEngine().ExecuteAsync("./Respaldos/test.sql.gz", CancellationToken.None);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public async Task ExecuteAsync_Should_Return_Failure_When_Process_Exits_NonZero()
    {
        _processRunnerMock
            .Setup(r => r.RunAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProcessResult(1, "", "pg_dump: error: connection failed"));

        var result = await CreateEngine().ExecuteAsync("./Respaldos/test.sql.gz", CancellationToken.None);

        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().Contain("connection failed");
    }

    [Fact]
    public async Task ExecuteAsync_Should_Return_Failure_When_Process_Throws_Timeout()
    {
        _processRunnerMock
            .Setup(r => r.RunAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TimeoutException("Process timed out after 300s"));

        var result = await CreateEngine().ExecuteAsync("./Respaldos/test.sql.gz", CancellationToken.None);

        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().Contain("timed out");
    }

    [Fact]
    public async Task ExecuteAsync_Should_Build_Correct_Command_For_PostgreSQL()
    {
        string? capturedFileName = null;
        string? capturedArgs = null;

        _processRunnerMock
            .Setup(r => r.RunAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, int, CancellationToken>((f, a, _, _) =>
            {
                capturedFileName = f;
                capturedArgs = a;
            })
            .ReturnsAsync(new ProcessResult(0, "", ""));

        await CreateEngine().ExecuteAsync("./Respaldos/dump.sql.gz", CancellationToken.None);

        capturedFileName.Should().EndWith("pg_dump.exe");
        capturedArgs.Should().Contain("--no-owner");
        capturedArgs.Should().Contain("--compress=9");
        capturedArgs.Should().Contain("--dbname=\"DocFlowTest\"");
    }
}
