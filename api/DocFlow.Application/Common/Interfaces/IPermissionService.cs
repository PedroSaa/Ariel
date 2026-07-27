namespace DocFlow.Application.Common.Interfaces;

public interface IPermissionService
{
    Task<bool> UserHasPermissionAsync(Guid userId, string permissionName, CancellationToken ct = default);
    Task InvalidateUserAsync(Guid userId);
    Task InvalidateAllAsync();
}
