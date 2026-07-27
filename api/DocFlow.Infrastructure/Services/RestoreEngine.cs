using System.IO.Compression;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

public sealed class RestoreEngine : IRestoreEngine
{
    private readonly IProcessRunner _processRunner;
    private readonly ILogger<RestoreEngine> _logger;
    private readonly BackupSettings _settings;

    public RestoreEngine(
        IProcessRunner processRunner,
        ILogger<RestoreEngine> logger,
        BackupSettings settings)
    {
        _processRunner = processRunner;
        _logger = logger;
        _settings = settings;
    }

    public async Task<RestoreResult> ExecuteAsync(string inputFilePath, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_settings.DatabaseName))
            return new RestoreResult(false, "BackupSettings.DatabaseName no está configurado.");

        var restoreInputPath = inputFilePath;
        string? tempRestoreFile = null;
        string? tempRestoreScriptFile = null;
        string? previousPgPassword = null;

        try
        {
            if (_settings.Provider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase) && IsGzipFile(inputFilePath))
            {
                tempRestoreFile = await DecompressToTempSqlAsync(inputFilePath, ct);
                tempRestoreScriptFile = await PreparePostgresRestoreScriptAsync(tempRestoreFile, ct);
                restoreInputPath = tempRestoreScriptFile;
            }

            var (fileName, args, capturedPreviousPgPassword) = BuildCommand(restoreInputPath);
            previousPgPassword = capturedPreviousPgPassword;

            _logger.LogInformation(
                "Running restore: {FileName} {Args}",
                fileName, args);

            var processResult = await _processRunner.RunAsync(
                fileName,
                args,
                _settings.TimeoutSeconds,
                ct);

            if (processResult.ExitCode != 0)
            {
                _logger.LogError(
                    "Restore failed with exit code {ExitCode}: {Error}",
                    processResult.ExitCode, processResult.StandardError);

                return new RestoreResult(false,
                    processResult.StandardError ?? $"Process exited with code {processResult.ExitCode}");
            }

            _logger.LogInformation(
                "Restore completed successfully: {Path}",
                inputFilePath);

            return new RestoreResult(true, null);
        }
        catch (OperationCanceledException)
        {
            _logger.LogError("Restore timed out after {Timeout}s", _settings.TimeoutSeconds);
            return new RestoreResult(false, $"Process timed out after {_settings.TimeoutSeconds}s");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Restore failed with unexpected error");
            return new RestoreResult(false, ex.Message);
        }
        finally
        {
            if (previousPgPassword is not null || !string.IsNullOrEmpty(_settings.PgPassword))
            {
                Environment.SetEnvironmentVariable("PGPASSWORD", previousPgPassword);
            }

            if (!string.IsNullOrWhiteSpace(tempRestoreFile))
            {
                try
                {
                    if (File.Exists(tempRestoreFile))
                        File.Delete(tempRestoreFile);

                    if (!string.IsNullOrWhiteSpace(tempRestoreScriptFile) && File.Exists(tempRestoreScriptFile))
                        File.Delete(tempRestoreScriptFile);
                }
                catch
                {
                    // Best-effort cleanup.
                }
            }
        }
    }

    private (string FileName, string Arguments, string? PreviousPgPassword) BuildCommand(string inputFilePath)
    {
        return _settings.Provider switch
        {
            "PostgreSQL" => BuildPgRestoreCommand(inputFilePath),
            "SqlServer" => BuildSqlCmdCommand(inputFilePath),
            _ => BuildPgRestoreCommand(inputFilePath)
        };
    }

    private (string FileName, string Arguments, string? PreviousPgPassword) BuildSqlCmdCommand(string inputFilePath)
    {
        var args =
            $"-S . " +
            $"-d \"{_settings.DatabaseName}\" " +
            $"-i \"{inputFilePath}\"";

        return ("sqlcmd", args, null);
    }

    private (string FileName, string Arguments, string? PreviousPgPassword) BuildPgRestoreCommand(string inputFilePath)
    {
        var fileName = ExecutableLocator.Resolve(_settings.PgRestorePath, "psql");
        var host = _settings.PgHost ?? "localhost";
        var port = _settings.PgPort;
        var username = _settings.PgUsername ?? Environment.UserName;
        var args =
            $"-v ON_ERROR_STOP=1 " +
            $"--host={host} " +
            $"--port={port} " +
            $"--username={username} " +
            $"--no-password " +
            $"--dbname=\"{_settings.DatabaseName}\" " +
            $"--file=\"{inputFilePath}\"";

        var previousPgPassword = Environment.GetEnvironmentVariable("PGPASSWORD");
        if (!string.IsNullOrEmpty(_settings.PgPassword))
        {
            Environment.SetEnvironmentVariable("PGPASSWORD", _settings.PgPassword);
            _logger.LogInformation("PGPASSWORD set for restore (was: {Previous})", previousPgPassword is not null ? "(set)" : "(none)");
        }

        return (fileName, args, previousPgPassword);
    }

    private static bool IsGzipFile(string inputFilePath)
    {
        using var stream = File.OpenRead(inputFilePath);
        return stream.ReadByte() == 0x1F && stream.ReadByte() == 0x8B;
    }

    private static async Task<string> DecompressToTempSqlAsync(string inputFilePath, CancellationToken ct)
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"docflow-restore-{Guid.NewGuid():N}.sql");

        await using var input = File.OpenRead(inputFilePath);
        await using var gzip = new GZipStream(input, CompressionMode.Decompress);
        await using var output = File.Create(tempFile);
        await gzip.CopyToAsync(output, ct);

        return tempFile;
    }

    private static async Task<string> PreparePostgresRestoreScriptAsync(string decompressedSqlPath, CancellationToken ct)
    {
        var restoreScriptPath = Path.Combine(Path.GetTempPath(), $"docflow-restore-{Guid.NewGuid():N}.restore.sql");

        const string schemaReset = "DROP SCHEMA IF EXISTS docflow CASCADE;\nCREATE SCHEMA docflow;\n";

        await using var output = File.Create(restoreScriptPath);
        await using var writer = new StreamWriter(output);
        await writer.WriteAsync(schemaReset.AsMemory(), ct);

        await using var input = File.OpenRead(decompressedSqlPath);
        using var reader = new StreamReader(input);
        var sql = await reader.ReadToEndAsync(ct);
        await writer.WriteAsync(sql.AsMemory(), ct);
        await writer.FlushAsync(ct);

        return restoreScriptPath;
    }
}
