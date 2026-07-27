using DocFlow.Application.Admin.Respaldos.Interfaces;
using DocFlow.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

public sealed class BackupEngine : IBackupEngine
{
    private readonly IProcessRunner _processRunner;
    private readonly ILogger<BackupEngine> _logger;
    private readonly BackupSettings _settings;

    public BackupEngine(
        IProcessRunner processRunner,
        ILogger<BackupEngine> logger,
        BackupSettings settings)
    {
        _processRunner = processRunner;
        _logger = logger;
        _settings = settings;
    }

    public async Task<BackupResult> ExecuteAsync(string outputFilePath, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_settings.DatabaseName))
            return new BackupResult(false, 0, "BackupSettings.DatabaseName no está configurado.");

        var (fileName, args) = BuildCommand(outputFilePath);

        _logger.LogInformation(
            "Running backup: {FileName} {Args}",
            fileName, args);

        try
        {
            // Ensure output directory exists (pg_dump won't create it)
            var outputDir = System.IO.Path.GetDirectoryName(outputFilePath);
            if (!string.IsNullOrEmpty(outputDir))
                System.IO.Directory.CreateDirectory(outputDir);

            var processResult = await _processRunner.RunAsync(
                fileName,
                args,
                _settings.TimeoutSeconds,
                ct);

            if (processResult.ExitCode != 0)
            {
                _logger.LogError(
                    "Backup failed with exit code {ExitCode}: {Error}",
                    processResult.ExitCode, processResult.StandardError);

                return new BackupResult(false, 0,
                    processResult.StandardError ?? $"Process exited with code {processResult.ExitCode}");
            }

            // Get the actual file size. If the file doesn't exist (e.g., dry run), use 0.
            var fileInfo = new System.IO.FileInfo(outputFilePath);
            var bytesWritten = fileInfo.Exists ? fileInfo.Length : 0;

            _logger.LogInformation(
                "Backup completed successfully: {Path} ({Bytes} bytes)",
                outputFilePath, bytesWritten);

            return new BackupResult(true, bytesWritten, null);
        }
        catch (OperationCanceledException)
        {
            _logger.LogError("Backup timed out after {Timeout}s", _settings.TimeoutSeconds);
            return new BackupResult(false, 0,
                $"Process timed out after {_settings.TimeoutSeconds}s");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Backup failed with unexpected error");
            return new BackupResult(false, 0, ex.Message);
        }
    }

    private (string FileName, string Arguments) BuildCommand(string outputFilePath)
    {
        return _settings.Provider switch
        {
            "PostgreSQL" => BuildPgDumpCommand(outputFilePath),
            "SqlServer" => BuildSqlCmdCommand(outputFilePath),
            _ => BuildPgDumpCommand(outputFilePath)
        };
    }

    private (string FileName, string Arguments) BuildSqlCmdCommand(string outputFilePath)
    {
        var args =
            $"-S . " +
            $"-d \"{_settings.DatabaseName}\" " +
            $"-o \"{outputFilePath}\"";

        return ("sqlcmd", args);
    }

    private (string FileName, string Arguments) BuildPgDumpCommand(string outputFilePath)
    {
        var fileName = ExecutableLocator.Resolve(_settings.PgDumpPath, "pg_dump");

        var host = _settings.PgHost ?? "localhost";
        var port = _settings.PgPort;
        var username = _settings.PgUsername ?? Environment.UserName;

        var args =
            $"--verbose " +
            $"--compress=9 " +
            $"--no-owner " +
            $"--no-sync " +
            $"--no-password " +
            $"--host={host} " +
            $"--port={port} " +
            $"--username={username} " +
            $"--file=\"{outputFilePath}\" " +
            $"--dbname=\"{_settings.DatabaseName}\"";

        // Set PGPASSWORD so pg_dump doesn't prompt for credentials and hang
        var previousPgPassword = System.Environment.GetEnvironmentVariable("PGPASSWORD");
        if (!string.IsNullOrEmpty(_settings.PgPassword))
        {
            System.Environment.SetEnvironmentVariable("PGPASSWORD", _settings.PgPassword);
            _logger.LogInformation("PGPASSWORD set (was: {Previous})",
                previousPgPassword is not null ? "(set)" : "(none)");
        }

        // Set lock_timeout so pg_dump doesn't hang indefinitely if a table is locked
        var previousPgOptions = System.Environment.GetEnvironmentVariable("PGOPTIONS");
        System.Environment.SetEnvironmentVariable("PGOPTIONS",
            "-c lock_timeout=30s");
        _logger.LogInformation("PGOPTIONS set to lock_timeout=30s (was: {Previous})", previousPgOptions ?? "(none)");

        return (fileName, args);
    }
}
