namespace DocFlow.Domain.Interfaces;

public interface IRestoreEngine
{
    Task<RestoreResult> ExecuteAsync(string inputFilePath, CancellationToken ct);
}

public record RestoreResult(bool Success, string? ErrorMessage);
