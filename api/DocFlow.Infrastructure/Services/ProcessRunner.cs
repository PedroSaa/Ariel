using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Runs an external process and captures its output, error, and exit code.
/// Kills the process if it exceeds the specified timeout.
/// </summary>
public sealed class ProcessRunner : IProcessRunner
{
    private readonly ILogger<ProcessRunner> _logger;

    public ProcessRunner(ILogger<ProcessRunner> logger)
    {
        _logger = logger;
    }

    public async Task<ProcessResult> RunAsync(
        string fileName,
        string arguments,
        int timeoutSeconds,
        CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            },
            EnableRaisingEvents = true
        };

        var outputBuilder = new System.Text.StringBuilder();
        var errorBuilder = new System.Text.StringBuilder();

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null)
                outputBuilder.AppendLine(e.Data);
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null)
            {
                errorBuilder.AppendLine(e.Data);
                _logger.LogDebug("[STDERR] {Data}", e.Data);
            }
        };

        _logger.LogDebug(
            "Starting process: {FileName} {Arguments}",
            fileName, arguments);

        try
        {
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            await process.WaitForExitAsync(cts.Token);

            if (!process.HasExited)
            {
                _logger.LogWarning(
                    "Process {FileName} timed out after {Timeout}s — killing",
                    fileName, timeoutSeconds);

                process.Kill(entireProcessTree: true);
                throw new OperationCanceledException(
                    $"Process timed out after {timeoutSeconds}s");
            }

            return new ProcessResult(
                process.ExitCode,
                outputBuilder.ToString(),
                errorBuilder.ToString());
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Timeout from our CancellationTokenSource
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
            throw new OperationCanceledException(
                $"Process timed out after {timeoutSeconds}s");
        }
    }
}
