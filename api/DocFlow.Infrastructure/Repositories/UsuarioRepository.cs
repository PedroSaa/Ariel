using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly DocFlowDbContext _db;

    public UsuarioRepository(DocFlowDbContext db)
    {
        _db = db;
    }

    private IQueryable<SeUsuari> Query() => _db.SeUsuaris
        .Include(u => u.Personal)
        .Include(u => u.Rol)
        .Include(u => u.Departamento);

    private static Usuario ToLegacy(SeUsuari usuario)
    {
        var legacy = Usuario.Crear(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Email,
            usuario.DepartamentoId,
            usuario.PasswordHash,
            usuario.RolId);

        if (!usuario.Activo)
            legacy.Desactivar();

        if (!string.IsNullOrWhiteSpace(usuario.Rut))
            legacy.SetRut(usuario.Rut);

        if (!string.IsNullOrWhiteSpace(usuario.ClaveUnicaId))
            legacy.SetClaveUnicaId(usuario.ClaveUnicaId);

        if (!string.IsNullOrWhiteSpace(usuario.MfaSecretKey))
        {
            legacy.SetMfaSecretKey(usuario.MfaSecretKey);
            legacy.ConfirmMfa();
        }

        return legacy;
    }

    public async Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var usuario = await Query().FirstOrDefaultAsync(u => u.Email == email, ct);
        return usuario is null ? null : ToLegacy(usuario);
    }

    public async Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var usuario = await Query().FirstOrDefaultAsync(u => u.Id == id, ct);
        return usuario is null ? null : ToLegacy(usuario);
    }

    public async Task<Usuario?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = SeUsuari.ComputeTokenHash(refreshToken);
        var usuario = await Query().FirstOrDefaultAsync(u => u.RefreshTokenHash == hash, ct);
        return usuario is null ? null : ToLegacy(usuario);
    }

    public async Task<Usuario?> GetFirstByRoleAsync(string roleName, CancellationToken ct = default)
    {
        var usuario = await Query().FirstOrDefaultAsync(u => u.Rol!.Nombre == roleName && u.Activo, ct);
        return usuario is null ? null : ToLegacy(usuario);
    }

    public async Task<Usuario?> GetByRutAsync(string rut, CancellationToken ct = default)
    {
        var usuario = await Query().FirstOrDefaultAsync(u => u.Rut == rut, ct);
        return usuario is null ? null : ToLegacy(usuario);
    }

    public async Task SaveAsync(Usuario usuario, CancellationToken ct = default)
    {
        var entity = await _db.SeUsuaris
            .Include(x => x.Personal)
            .FirstOrDefaultAsync(x => x.UsuarioId == usuario.Id, ct);

        if (entity is null)
        {
            var usucod = string.IsNullOrWhiteSpace(usuario.Email)
                ? usuario.Id.ToString("N")
                : usuario.Email.Split('@')[0];

            var personal = SePersonal.Crear(
                usucod,
                usuario.NombreCompleto,
                correo: usuario.Email,
                rut: usuario.Rut,
                estado: usuario.Activo);

            entity = SeUsuari.Crear(
                usuario.Id,
                usucod,
                usuario.PasswordHash,
                usuario.RolId,
                usuario.DepartamentoId,
                estadoCuenta: usuario.Activo,
                mfaSecretKey: usuario.MfaSecretKey,
                claveUnicaId: usuario.ClaveUnicaId);

            entity.VincularPersonal(personal);
            _db.SePersonales.Add(personal);
            _db.SeUsuaris.Add(entity);
        }
        else
        {
            entity.ActualizarAcceso(usuario.RolId, usuario.DepartamentoId, usuario.Activo);
            entity.SetPassword(usuario.PasswordHash);

            if (!string.IsNullOrWhiteSpace(usuario.MfaSecretKey))
                entity.EstablecerMfa(usuario.MfaSecretKey);

            if (!string.IsNullOrWhiteSpace(usuario.ClaveUnicaId))
                entity.EstablecerClaveUnicaId(usuario.ClaveUnicaId);

            if (!string.IsNullOrWhiteSpace(usuario.Email) && entity.Personal is not null)
            {
                entity.Personal.Actualizar(
                    usuario.NombreCompleto,
                    correo: usuario.Email,
                    rut: usuario.Rut);
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}
