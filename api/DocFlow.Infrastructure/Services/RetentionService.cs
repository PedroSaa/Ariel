using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

public interface IRetentionService
{
    Task EnforceAsync(DateTime? utcNow = null);
}

public sealed class RetentionService : IRetentionService
{
    private readonly IRespaldoRepository _repo;
    private readonly ILogger<RetentionService> _logger;

    public RetentionService(
        IRespaldoRepository repo,
        ILogger<RetentionService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task EnforceAsync(DateTime? utcNow = null)
    {
        var config = await _repo.GetRespaldoConfigAsync();
        if (config is null)
        {
            _logger.LogWarning("Retention check: no RespaldoConfig found — skipping");
            return;
        }

        var now = utcNow ?? DateTime.UtcNow;
        var retentionCutoff = now.AddDays(-config.RetentionDays);

        var expired = await _repo.GetExpiredAsync(config.MaxBackupCount, retentionCutoff);
        var expiredList = expired.ToList();

        if (expiredList.Count == 0)
        {
            _logger.LogInformation(
                "Retention check: no backups to delete (count within limit and nothing expired)");
            return;
        }

        _logger.LogInformation(
            "Retention: deleting {Count} expired/excess backup(s) (max={Max}, retention={Days}d)",
            expiredList.Count, config.MaxBackupCount, config.RetentionDays);

        // Delete files from disk first
        foreach (var respaldo in expiredList)
        {
            if (!string.IsNullOrEmpty(respaldo.Ruta) && System.IO.File.Exists(respaldo.Ruta))
            {
                try
                {
                    System.IO.File.Delete(respaldo.Ruta);
                    _logger.LogDebug("Deleted file: {Path}", respaldo.Ruta);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Could not delete file: {Path}", respaldo.Ruta);
                }
            }
        }

        await _repo.DeleteRangeAsync(expiredList);
    }
}
