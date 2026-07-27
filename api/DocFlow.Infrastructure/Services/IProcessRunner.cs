namespace DocFlow.Infrastructure.Services;

public interface IProcessRunner
{
    Task<ProcessResult> RunAsync(
        string fileName,
        string arguments,
        int timeoutSeconds,
        CancellationToken ct);
}

public record ProcessResult(int ExitCode, string StandardOutput, string StandardError);
