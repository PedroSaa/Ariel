using DocFlow.Application.Common.Interfaces;
using DocFlow.Application.Common.Authorization;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace DocFlow.Infrastructure.Services;

public class PermissionService : IPermissionService
{
    private readonly ISeUsuariRepository _usuarioRepo;
    private readonly IRolRepository _rolRepo;
    private readonly Dictionary<Guid, CacheEntry> _cache = new();
    private readonly TimeSpan _ttl;

    public PermissionService(ISeUsuariRepository usuarioRepo, IRolRepository rolRepo)
        : this(usuarioRepo, rolRepo, TimeSpan.FromMinutes(5))
    {
    }

    public PermissionService(ISeUsuariRepository usuarioRepo, IRolRepository rolRepo, TimeSpan ttl)
    {
        _usuarioRepo = usuarioRepo;
        _rolRepo = rolRepo;
        _ttl = ttl;
    }

    public Task InvalidateUserAsync(Guid userId)
    {
        _cache.Remove(userId);
        return Task.CompletedTask;
    }

    public Task InvalidateAllAsync()
    {
        _cache.Clear();
        return Task.CompletedTask;
    }

    public async Task<bool> UserHasPermissionAsync(Guid userId, string permissionName, CancellationToken ct = default)
    {
        var normalizedPermissionName = PermissionCatalog.Normalize(permissionName);

        // Check cache with TTL
        if (_cache.TryGetValue(userId, out var entry) && !entry.IsExpired(_ttl))
            return entry.Permissions.Contains(normalizedPermissionName);

        var usuario = await _usuarioRepo.GetByIdAsync(userId, ct);
        if (usuario is null || usuario.RolId is null)
            return false;

        var rol = await _rolRepo.GetByIdWithPermisosAsync(usuario.RolId.Value);
        if (rol is null)
            return false;

        var permissions = rol.RolPermisos
            .Select(rp => PermissionCatalog.Normalize(rp.Permiso.Nombre))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        _cache[userId] = new CacheEntry(permissions, DateTime.UtcNow);

        return permissions.Contains(normalizedPermissionName);
    }

    private readonly record struct CacheEntry(HashSet<string> Permissions, DateTime CreatedAt)
    {
        public bool IsExpired(TimeSpan ttl) => DateTime.UtcNow - CreatedAt > ttl;
    }
}
