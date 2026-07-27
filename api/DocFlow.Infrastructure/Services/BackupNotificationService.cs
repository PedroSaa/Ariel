using DocFlow.Application.Admin.Respaldos.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Stub implementation of <see cref="IBackupNotificationService"/>.
/// Currently logs all notifications. Prepared for SMTP integration.
/// </summary>
public sealed class BackupNotificationService : IBackupNotificationService
{
    private readonly ILogger<BackupNotificationService> _logger;

    public BackupNotificationService(ILogger<BackupNotificationService> logger)
    {
        _logger = logger;
    }

    public Task NotifyBackupFailedAsync(string backupName, string error)
    {
        _logger.LogWarning(
            "[NOTIFICATION] Backup failed: {BackupName} — {Error}",
            backupName, error);
        return Task.CompletedTask;
    }

    public Task NotifyRestoreCompletedAsync(string backupName)
    {
        _logger.LogInformation(
            "[NOTIFICATION] Restore completed: {BackupName}",
            backupName);
        return Task.CompletedTask;
    }

    public Task NotifyRestoreFailedAsync(string backupName, string error)
    {
        _logger.LogError(
            "[NOTIFICATION] Restore failed: {BackupName} — {Error}",
            backupName, error);
        return Task.CompletedTask;
    }
}
