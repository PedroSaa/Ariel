using System.IO.Compression;
using System.Text.RegularExpressions;
using DocFlow.Application.Admin.Respaldos.Interfaces;
using DocFlow.Infrastructure.Configuration;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class RestoreEngineTests
{
    private readonly Mock<IProcessRunner> _processRunnerMock = new(MockBehavior.Strict);
    private readonly Mock<ILogger<RestoreEngine>> _loggerMock = new();
    private readonly string _tempDir;
    private readonly BackupSettings _settings = new()
    {
        TimeoutSeconds = 300,
        Provider = "PostgreSQL",
    };

    public RestoreEngineTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"DocFlow-RestoreTests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _settings.DatabaseName = "DocFlowTest";
        _settings.PgHost = "localhost";
        _settings.PgPort = 5432;
        _settings.PgUsername = "postgres";
        _settings.PgPassword = "postgres";
        _settings.PgRestorePath = Path.Combine(_tempDir, "psql.exe");
        File.WriteAllText(_settings.PgRestorePath, "stub");
    }

    private RestoreEngine CreateEngine() => new(_processRunnerMock.Object, _loggerMock.Object, _settings);

    private string CreateGzipBackup(string name = "backup.sql.gz")
    {
        var path = Path.Combine(_tempDir, name);
        using var file = File.Create(path);
        using var gzip = new GZipStream(file, CompressionLevel.Optimal);
        using var writer = new StreamWriter(gzip);
        writer.WriteLine("-- PostgreSQL database dump");
        writer.WriteLine("CREATE TABLE demo(id integer);");
        return path;
    }

    [Fact]
    public async Task ExecuteAsync_Should_Decompress_Gzip_Backup_And_Invoke_Psql()
    {
        var inputPath = CreateGzipBackup();
        string? capturedFileName = null;
        string? capturedArgs = null;
        string? capturedScriptContent = null;

        _processRunnerMock
            .Setup(r => r.RunAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, int, CancellationToken>((fileName, args, _, _) =>
            {
                capturedFileName = fileName;
                capturedArgs = args;
                var match = Regex.Match(args, "--file=\"(?<path>[^\"]+)\"");
                match.Success.Should().BeTrue();
                capturedScriptContent = File.ReadAllText(match.Groups["path"].Value);
            })
            .ReturnsAsync(new ProcessResult(0, "restored", ""));

        var result = await CreateEngine().ExecuteAsync(inputPath, CancellationToken.None);

        result.Success.Should().BeTrue();
        capturedFileName.Should().EndWith("psql.exe");
        capturedArgs.Should().Contain("--host=localhost");
        capturedArgs.Should().Contain("--port=5432");
        capturedArgs.Should().Contain("--username=postgres");
        capturedArgs.Should().Contain("--no-password");
        capturedArgs.Should().Contain("--dbname=\"DocFlowTest\"");
        capturedArgs.Should().Contain("--file=\"");
        capturedArgs.Should().Contain(".sql\"");

        capturedScriptContent.Should().Contain("DROP SCHEMA IF EXISTS docflow CASCADE;");
        capturedScriptContent.Should().Contain("CREATE SCHEMA docflow;");
        File.Exists(inputPath).Should().BeTrue();
    }
}
