using DocFlow.Domain.Entities;
using DocFlow.Domain.Authorization;
using DocFlow.Domain.Entities.NumeracionesDocumento;
using DocFlow.Domain.Enums;
using DocFlow.Application.Common.Authorization;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Data;

public static class DataSeeder
{
    /// System seed: runs in ALL environments. Seeds RBAC (CatalogoPermisos, Roles,
    /// RolesPermisos), system config defaults, and assigns RolId to existing users.
    /// Idempotent — uses per-name/per-key UPSERT logic.
    /// </summary>
    public static async Task SeedSystemAsync(DocFlowDbContext db)
    {
        // ── 1. System config defaults (idempotent per-key upsert) ──
        var existingClaves = await db.ConfiguracionesSistema
            .Select(c => c.Clave)
            .ToListAsync();

        var allConfigEntries = new[]
        {
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000001"),
                "NombreInstitucion", "", "Nombre de la institución"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000002"),
                "LogoUrl", "", "URL del logo institucional"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000003"),
                "MaxAdjuntosMB", "10", "Tamaño máximo de adjuntos en MB"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000004"),
                "EmailSoporte", "", "Correo de soporte técnico"),
            // ── 7 Security policy keys ──
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000005"),
                "LockoutMaxIntentos", "5", "Fallos antes de bloqueo"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000006"),
                "LockoutDuracionMinutos", "30", "Duración del bloqueo"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000007"),
                "JwtExpirationMinutos", "480", "JWT access token validez"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000008"),
                "TotpWindowSegundos", "90", "Ventana TOTP"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-000000000009"),
                "PasswordMinLength", "8", "Largo mínimo de contraseña"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-00000000000a"),
                "PasswordRequireUpper", "true", "Exigir mayúscula"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-00000000000b"),
                "PasswordRequireSpecial", "true", "Exigir carácter especial"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-00000000000c"),
                "RequireMfaAdministradores", "false", "Exigir MFA a administradores"),
            ConfiguracionSistema.Crear(
                Guid.Parse("60000000-0000-0000-0000-00000000000d"),
                "RequireMfaOtrosUsuarios", "false", "Exigir MFA a otros usuarios"),
        };

        var newConfigEntries = allConfigEntries
            .Where(e => !existingClaves.Contains(e.Clave))
            .ToList();

        if (newConfigEntries.Count > 0)
        {
            db.ConfiguracionesSistema.AddRange(newConfigEntries);
            await db.SaveChangesAsync();
        }

        // ── 2. RBAC: CatalogoPermisos (per-name UPSERT) ──
        var existingPermisoNames = await db.CatalogoPermisos
            .Select(p => p.Nombre)
            .ToListAsync();
        var existingPermisoNameSet = new HashSet<string>(existingPermisoNames);

        var allPermisoDefs = PermissionCatalog.Seed()
            .Select(permission => new Permiso(
                permission.Id,
                permission.Name,
                permission.Description,
                permission.Group,
                esSistema: true))
            .ToArray();

        var newPermisos = allPermisoDefs
            .Where(p => !existingPermisoNameSet.Contains(p.Nombre))
            .ToList();

        if (newPermisos.Count > 0)
        {
            db.CatalogoPermisos.AddRange(newPermisos);
            await db.SaveChangesAsync();
        }

        // ── 3. RBAC: Dynamic roles (idempotent — check by name) ──
        var existingRoleNames = await db.Roles
            .Select(r => r.Nombre)
            .ToListAsync();
        var existingRoleNameSet = new HashSet<string>(existingRoleNames);

        var allRoleDefs = new (Guid Id, string Nombre, string Descripcion, string CodigoSistema, RoleGroup Grupo)[]
        {
            (Guid.Parse("30000000-0000-0000-0000-000000000001"), "Administrador", "Administrador del sistema", RoleCodes.Administrador, RoleGroup.Administrador),
            (Guid.Parse("30000000-0000-0000-0000-000000000002"), "Usuario", "Usuario estándar", RoleCodes.Usuario, RoleGroup.OtrosUsuarios),
            (Guid.Parse("30000000-0000-0000-0000-000000000003"), "Operador", "Operador del sistema", RoleCodes.Operador, RoleGroup.OtrosUsuarios),
            (Guid.Parse("30000000-0000-0000-0000-000000000004"), "MinistroDeFe", "Ministro de Fe", RoleCodes.MinistroDeFe, RoleGroup.OtrosUsuarios),
            (Guid.Parse("30000000-0000-0000-0000-000000000005"), "Receptor", "Receptor de documentos", RoleCodes.Receptor, RoleGroup.OtrosUsuarios),
            (Guid.Parse("30000000-0000-0000-0000-000000000006"), "Firmante", "Firmante de documentos", RoleCodes.Firmante, RoleGroup.OtrosUsuarios),
            (Guid.Parse("30000000-0000-0000-0000-000000000007"), "RRHH", "Recursos Humanos", RoleCodes.RRHH, RoleGroup.OtrosUsuarios),
            (Guid.Parse("30000000-0000-0000-0000-000000000008"), "Jefatura", "Jefatura", RoleCodes.Jefatura, RoleGroup.OtrosUsuarios),
        };

        var rolesToAdd = allRoleDefs
            .Where(r => !existingRoleNameSet.Contains(r.Nombre))
            .Select(r => new Rol(r.Id, r.Nombre, r.Descripcion, esSistema: true, codigoSistema: r.CodigoSistema, grupo: r.Grupo))
            .ToList();

        if (rolesToAdd.Count > 0)
        {
            db.Roles.AddRange(rolesToAdd);
            await db.SaveChangesAsync();
        }


        // ── 4. RBAC: RolesPermisos bridge (per-role UPSERT) ──
        var existingRolPermisos = await db.RolesPermisos.ToListAsync();
        var existingRolPermisoSet = existingRolPermisos
            .Select(rp => (rp.RolId, rp.PermisoId))
            .ToHashSet();

        // Fetch catalogo permisos by GUID for RP creation
        var dbPermisos = await db.CatalogoPermisos.ToListAsync();
        var permisoIdByName = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        foreach (var permiso in dbPermisos)
            permisoIdByName[permiso.Nombre] = permiso.Id;
        foreach (var permiso in newPermisos)
            permisoIdByName[permiso.Nombre] = permiso.Id;

        var permisoNameById = allPermisoDefs.ToDictionary(p => p.Id, p => p.Nombre);

        Guid ResolvePermissionId(Guid desiredPermisoId)
        {
            return permisoNameById.TryGetValue(desiredPermisoId, out var permisoNombre) &&
                   permisoIdByName.TryGetValue(permisoNombre, out var actualId)
                ? actualId
                : desiredPermisoId;
        }

        // Helper: create RolPermiso only if not already present
        RolPermiso? RpIfMissing(Guid rolId, Guid permisoId)
        {
            var actualPermisoId = ResolvePermissionId(permisoId);

            if (!existingRolPermisoSet.Contains((rolId, actualPermisoId)))
                return new RolPermiso(rolId, actualPermisoId);
            return null;
        }

        var rolAdminId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        var rolUsuarioId = Guid.Parse("30000000-0000-0000-0000-000000000002");
        var rolOperadorId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        var rolMinistroDeFeId = Guid.Parse("30000000-0000-0000-0000-000000000004");
        var rolReceptorId = Guid.Parse("30000000-0000-0000-0000-000000000005");
        var rolFirmanteId = Guid.Parse("30000000-0000-0000-0000-000000000006");
        var rolRRHHId = Guid.Parse("30000000-0000-0000-0000-000000000007");
        var rolJefaturaId = Guid.Parse("30000000-0000-0000-0000-000000000008");

        // Permission GUID helpers (must match allPermisoDefs above)
        static Guid P(string hex) => Guid.Parse($"a{hex}");

        // Bandeja (7)
        var pBandejaVer = P("1000000-0000-0000-0000-000000000001");
        var pBandejaRecibir = P("1000000-0000-0000-0000-000000000002");
        var pBandejaDerivar = P("1000000-0000-0000-0000-000000000003");
        var pBandejaReenviar = P("1000000-0000-0000-0000-000000000004");
        var pBandejaDevolver = P("1000000-0000-0000-0000-000000000005");
        var pBandejaArchivar = P("1000000-0000-0000-0000-000000000006");
        var pBandejaAnular = P("1000000-0000-0000-0000-000000000007");

        // Documentos (5)
        var pDocCrear = P("2000000-0000-0000-0000-000000000001");
        var pDocEditar = P("2000000-0000-0000-0000-000000000002");
        var pDocEliminar = P("2000000-0000-0000-0000-000000000003");
        var pDocFirmar = P("2000000-0000-0000-0000-000000000004");
        var pDocVer = P("2000000-0000-0000-0000-000000000005");

        // Main modules (view)
        var pDespachoVer = P("2100000-0000-0000-0000-000000000001");
        var pExpedientesVer = P("2100000-0000-0000-0000-000000000002");
        var pArchivadoresVer = P("2100000-0000-0000-0000-000000000003");
        var pProveedoresVer = P("2100000-0000-0000-0000-000000000004");
        var pFacturasVer = P("2100000-0000-0000-0000-000000000005");
        var pFirmasVer = P("2100000-0000-0000-0000-000000000006");
        var pOirsVer = P("2100000-0000-0000-0000-000000000007");
        var pExpedientesGestionar = P("2200000-0000-0000-0000-000000000001");
        var pArchivadoresGestionar = P("2200000-0000-0000-0000-000000000002");
        var pProveedoresGestionar = P("2200000-0000-0000-0000-000000000003");
        var pFacturasGestionar = P("2200000-0000-0000-0000-000000000004");
        var pOirsGestionar = P("2200000-0000-0000-0000-000000000005");
        var pFirmasGestionar = P("2200000-0000-0000-0000-000000000006");

        // Admin legacy (16)
        var pAdminUsuariosVer = P("3000000-0000-0000-0000-000000000001");
        var pAdminUsuariosCrear = P("3000000-0000-0000-0000-000000000002");
        var pAdminUsuariosEditar = P("3000000-0000-0000-0000-000000000003");
        var pAdminUsuariosDesactivar = P("3000000-0000-0000-0000-000000000004");
        var pAdminUsuariosResetPass = P("3000000-0000-0000-0000-000000000005");
        var pAdminRolesVer = P("3000000-0000-0000-0000-000000000006");
        var pAdminRolesCrear = P("3000000-0000-0000-0000-000000000007");
        var pAdminRolesEditar = P("3000000-0000-0000-0000-000000000008");
        var pAdminRolesEliminar = P("3000000-0000-0000-0000-000000000009");
        var pAdminRolesPermisos = P("3000000-0000-0000-0000-00000000000a");
        var pAdminDepartamentos = P("3000000-0000-0000-0000-00000000000b");
        var pAdminConfiguracion = P("3000000-0000-0000-0000-00000000000c");
        var pAdminIntegraciones = P("3000000-0000-0000-0000-00000000000d");
        var pAdminAuditoriaVer = P("3000000-0000-0000-0000-00000000000e");
        var pAdminRespaldos = P("3000000-0000-0000-0000-00000000000f");

        // Admin dot-notation (12)
        var pAdminUsuariosActivar = P("3000000-0000-0000-0000-000000000010");
        var pAdminUsuariosBloquear = P("3000000-0000-0000-0000-000000000023");
        var pAdminDepartamentosVer = P("3000000-0000-0000-0000-000000000011");
        var pAdminDepartamentosEditar = P("3000000-0000-0000-0000-000000000012");
        var pAdminConfigVer = P("3000000-0000-0000-0000-000000000013");
        var pAdminConfigEditar = P("3000000-0000-0000-0000-000000000014");
        var pAdminIntegracionesVer = P("3000000-0000-0000-0000-000000000015");
        var pAdminIntegracionesEditar = P("3000000-0000-0000-0000-000000000016");
        var pAdminRespaldosCrear = P("3000000-0000-0000-0000-000000000017");
        var pAdminRespaldosVer = P("3000000-0000-0000-0000-000000000018");
        var pAdminRespaldosEditar = P("3000000-0000-0000-0000-000000000019");
        var pAdminCatalogos = P("3000000-0000-0000-0000-000000000020");
        var pAdminCatalogosVer = P("3000000-0000-0000-0000-000000000021");
        var pAdminCatalogosEditar = P("3000000-0000-0000-0000-000000000022");

        // Reportes (2)
        var pReportesGenerar = P("4000000-0000-0000-0000-000000000001");
        var pReportesProgramar = P("4000000-0000-0000-0000-000000000002");

        // RRHH / Marcajes (2)
        var pRRHHGestionar = P("5000000-0000-0000-0000-000000000001");
        var pMarcajesRevisarEquipo = P("5000000-0000-0000-0000-000000000002");

        var newRpEntries = new List<RolPermiso?>();

        // ── Administrador: ALL 58 permissions ──
        var adminPermisoIds = new[]
        {
            pBandejaVer, pBandejaRecibir, pBandejaDerivar, pBandejaReenviar, pBandejaDevolver,
            pBandejaArchivar, pBandejaAnular,
            pDocCrear, pDocEditar, pDocEliminar, pDocFirmar, pDocVer,
            pDespachoVer, pExpedientesVer, pArchivadoresVer, pProveedoresVer, pFacturasVer, pFirmasVer, pOirsVer,
            pExpedientesGestionar, pArchivadoresGestionar, pProveedoresGestionar, pFacturasGestionar, pOirsGestionar, pFirmasGestionar,
            pAdminUsuariosVer, pAdminUsuariosCrear, pAdminUsuariosEditar, pAdminUsuariosDesactivar,
            pAdminUsuariosResetPass, pAdminUsuariosActivar, pAdminUsuariosBloquear,
            pAdminRolesVer, pAdminRolesCrear, pAdminRolesEditar, pAdminRolesEliminar, pAdminRolesPermisos,
            pAdminDepartamentos, pAdminConfiguracion, pAdminIntegraciones, pAdminAuditoriaVer, pAdminRespaldos,
            pAdminCatalogos, pAdminCatalogosVer, pAdminCatalogosEditar,
            pAdminDepartamentosVer, pAdminDepartamentosEditar, pAdminConfigVer, pAdminConfigEditar,
            pAdminIntegracionesVer, pAdminIntegracionesEditar,
            pAdminRespaldosCrear, pAdminRespaldosVer, pAdminRespaldosEditar,
            pReportesGenerar, pReportesProgramar,
            pRRHHGestionar, pMarcajesRevisarEquipo,
        };
        newRpEntries.AddRange(adminPermisoIds.Select(pid => RpIfMissing(rolAdminId, pid)));

        // ── Usuario: bandeja.* (7) + documentos.(crear,editar,eliminar) = 10 ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolUsuarioId, pBandejaVer), RpIfMissing(rolUsuarioId, pBandejaRecibir),
            RpIfMissing(rolUsuarioId, pBandejaDerivar), RpIfMissing(rolUsuarioId, pBandejaReenviar),
            RpIfMissing(rolUsuarioId, pBandejaDevolver), RpIfMissing(rolUsuarioId, pBandejaArchivar),
            RpIfMissing(rolUsuarioId, pBandejaAnular),
            RpIfMissing(rolUsuarioId, pDocCrear), RpIfMissing(rolUsuarioId, pDocEditar),
            RpIfMissing(rolUsuarioId, pDocEliminar), RpIfMissing(rolUsuarioId, pDocVer),
            RpIfMissing(rolUsuarioId, pDespachoVer), RpIfMissing(rolUsuarioId, pExpedientesVer),
            RpIfMissing(rolUsuarioId, pArchivadoresVer), RpIfMissing(rolUsuarioId, pProveedoresVer),
            RpIfMissing(rolUsuarioId, pFacturasVer), RpIfMissing(rolUsuarioId, pFirmasVer), RpIfMissing(rolUsuarioId, pOirsVer),
        });

        // ── Operador: same as Usuario (10) ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolOperadorId, pBandejaVer), RpIfMissing(rolOperadorId, pBandejaRecibir),
            RpIfMissing(rolOperadorId, pBandejaDerivar), RpIfMissing(rolOperadorId, pBandejaReenviar),
            RpIfMissing(rolOperadorId, pBandejaDevolver), RpIfMissing(rolOperadorId, pBandejaArchivar),
            RpIfMissing(rolOperadorId, pBandejaAnular),
            RpIfMissing(rolOperadorId, pDocCrear), RpIfMissing(rolOperadorId, pDocEditar),
            RpIfMissing(rolOperadorId, pDocEliminar), RpIfMissing(rolOperadorId, pDocVer),
            RpIfMissing(rolOperadorId, pDespachoVer), RpIfMissing(rolOperadorId, pExpedientesVer),
            RpIfMissing(rolOperadorId, pArchivadoresVer), RpIfMissing(rolOperadorId, pProveedoresVer),
            RpIfMissing(rolOperadorId, pFacturasVer), RpIfMissing(rolOperadorId, pFirmasVer), RpIfMissing(rolOperadorId, pOirsVer),
        });

        // ── MinistroDeFe: bandeja.ver + documentos.firmar = 2 ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolMinistroDeFeId, pBandejaVer),
            RpIfMissing(rolMinistroDeFeId, pDocFirmar),
            RpIfMissing(rolMinistroDeFeId, pDocVer),
            RpIfMissing(rolMinistroDeFeId, pDespachoVer), RpIfMissing(rolMinistroDeFeId, pExpedientesVer),
            RpIfMissing(rolMinistroDeFeId, pArchivadoresVer), RpIfMissing(rolMinistroDeFeId, pProveedoresVer),
            RpIfMissing(rolMinistroDeFeId, pFacturasVer), RpIfMissing(rolMinistroDeFeId, pFirmasVer), RpIfMissing(rolMinistroDeFeId, pOirsVer),
            RpIfMissing(rolMinistroDeFeId, pFirmasGestionar),
        });

        // ── Receptor: bandeja.ver + recibir + derivar + devolver = 4 ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolReceptorId, pBandejaVer), RpIfMissing(rolReceptorId, pBandejaRecibir),
            RpIfMissing(rolReceptorId, pBandejaDerivar), RpIfMissing(rolReceptorId, pBandejaDevolver),
            RpIfMissing(rolReceptorId, pDocVer), RpIfMissing(rolReceptorId, pDespachoVer),
            RpIfMissing(rolReceptorId, pExpedientesVer), RpIfMissing(rolReceptorId, pArchivadoresVer),
            RpIfMissing(rolReceptorId, pProveedoresVer), RpIfMissing(rolReceptorId, pFacturasVer),
            RpIfMissing(rolReceptorId, pFirmasVer), RpIfMissing(rolReceptorId, pOirsVer),
        });

        // ── Firmante: bandeja.ver + documentos.firmar = 2 ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolFirmanteId, pBandejaVer),
            RpIfMissing(rolFirmanteId, pDocFirmar),
            RpIfMissing(rolFirmanteId, pDocVer),
            RpIfMissing(rolFirmanteId, pDespachoVer), RpIfMissing(rolFirmanteId, pExpedientesVer),
            RpIfMissing(rolFirmanteId, pArchivadoresVer), RpIfMissing(rolFirmanteId, pProveedoresVer),
            RpIfMissing(rolFirmanteId, pFacturasVer), RpIfMissing(rolFirmanteId, pFirmasVer), RpIfMissing(rolFirmanteId, pOirsVer),
            RpIfMissing(rolFirmanteId, pFirmasGestionar),
        });

        // ── RRHH: bandeja.ver + reportes.generar + rrhh.gestionar + marcajes.revisar-equipo = 4 ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolRRHHId, pBandejaVer),
            RpIfMissing(rolRRHHId, pReportesGenerar),
            RpIfMissing(rolRRHHId, pRRHHGestionar),
            RpIfMissing(rolRRHHId, pMarcajesRevisarEquipo),
            RpIfMissing(rolRRHHId, pDocVer), RpIfMissing(rolRRHHId, pDespachoVer),
            RpIfMissing(rolRRHHId, pExpedientesVer), RpIfMissing(rolRRHHId, pArchivadoresVer),
            RpIfMissing(rolRRHHId, pProveedoresVer), RpIfMissing(rolRRHHId, pFacturasVer),
            RpIfMissing(rolRRHHId, pFirmasVer), RpIfMissing(rolRRHHId, pOirsVer),
        });

        // ── Jefatura: bandeja.* (7) + documentos.* (4) + reportes.* (2) + rrhh/marcajes (2) = 15 ──
        newRpEntries.AddRange(new[]
        {
            RpIfMissing(rolJefaturaId, pBandejaVer), RpIfMissing(rolJefaturaId, pBandejaRecibir),
            RpIfMissing(rolJefaturaId, pBandejaDerivar), RpIfMissing(rolJefaturaId, pBandejaReenviar),
            RpIfMissing(rolJefaturaId, pBandejaDevolver), RpIfMissing(rolJefaturaId, pBandejaArchivar),
            RpIfMissing(rolJefaturaId, pBandejaAnular),
            RpIfMissing(rolJefaturaId, pDocCrear), RpIfMissing(rolJefaturaId, pDocEditar),
            RpIfMissing(rolJefaturaId, pDocEliminar), RpIfMissing(rolJefaturaId, pDocFirmar), RpIfMissing(rolJefaturaId, pDocVer),
            RpIfMissing(rolJefaturaId, pDespachoVer), RpIfMissing(rolJefaturaId, pExpedientesVer),
            RpIfMissing(rolJefaturaId, pArchivadoresVer), RpIfMissing(rolJefaturaId, pProveedoresVer),
            RpIfMissing(rolJefaturaId, pFacturasVer), RpIfMissing(rolJefaturaId, pFirmasVer), RpIfMissing(rolJefaturaId, pOirsVer),
            RpIfMissing(rolJefaturaId, pExpedientesGestionar), RpIfMissing(rolJefaturaId, pArchivadoresGestionar),
            RpIfMissing(rolJefaturaId, pProveedoresGestionar), RpIfMissing(rolJefaturaId, pFacturasGestionar),
            RpIfMissing(rolJefaturaId, pOirsGestionar), RpIfMissing(rolJefaturaId, pFirmasGestionar),
            RpIfMissing(rolJefaturaId, pReportesGenerar), RpIfMissing(rolJefaturaId, pReportesProgramar),
            RpIfMissing(rolJefaturaId, pRRHHGestionar), RpIfMissing(rolJefaturaId, pMarcajesRevisarEquipo),
        });

        var entriesToAdd = newRpEntries.Where(rp => rp is not null).Cast<RolPermiso>().ToList();
        if (entriesToAdd.Count > 0)
        {
            db.RolesPermisos.AddRange(entriesToAdd);
            await db.SaveChangesAsync();
        }

        // ── 5. RolId bridge: assign RolId to existing users without one ──
        var usersWithoutRolId = await db.SeUsuaris
            .Where(u => u.RolId == null)
            .ToListAsync();

        if (usersWithoutRolId.Count > 0)
        {
            var roles = await db.Roles.ToListAsync();
            foreach (var user in usersWithoutRolId)
            {
                var match = roles.FirstOrDefault(r =>
                    r.Nombre.Equals(user.Rol?.Nombre ?? "", StringComparison.OrdinalIgnoreCase));
                if (match is not null)
                {
                    user.ActualizarAcceso(match.Id, user.DepartamentoId, user.Activo);
                }
            }
            await db.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════
        // Catálogo de plantillas de numeración (8 opciones fijas de Genexus 18)
        // No depende de organización — es un catálogo de referencia.
        // ══════════════════════════════════════════════
        if (!await db.PlantillasNumeracion.AnyAsync())
        {
            db.PlantillasNumeracion.AddRange(
                new PlantillaNumeracion(0, "Solo correlativo", "{correlativo}"),
                new PlantillaNumeracion(1, "Sin número", null),
                new PlantillaNumeracion(2, "Solo correlativo (alternativo)", "{correlativo}"),
                new PlantillaNumeracion(3, "Correlativo / Año", "{correlativo}/{ano}"),
                new PlantillaNumeracion(4, "Correlativo / Fecha", "{correlativo}/{fecha:dd-MM-yyyy}/"),
                new PlantillaNumeracion(5, "Contador organismo / Fecha", "{contador_org}/{fecha:dd-MM-yyyy}"),
                new PlantillaNumeracion(6, "Sin número", null),
                new PlantillaNumeracion(7, "Sin número", null),
                new PlantillaNumeracion(8, "Sin número", null));
            await db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Legacy entry point: runs system seed + demo seed.
    /// Used by tests that call DataSeeder.SeedAsync directly.
    /// In Program.cs, SeedSystemAsync and SeedDemoAsync are called separately.
    /// </summary>
    public static async Task SeedAsync(DocFlowDbContext db)
    {
        await SeedSystemAsync(db);
        await SeedDemoAsync(db);
    }

    /// <summary>
    /// Demo/test data: runs ONLY in Development environment.
    /// Seeds integration stubs, departments, demo users, and sample documents.
    /// </summary>
    public static async Task SeedDemoAsync(DocFlowDbContext db)
    {
        // Seed integrations stubs (independent guard — does not block other seeds)
        if (!await db.ConfiguracionesIntegracion.AnyAsync())
        {
            db.ConfiguracionesIntegracion.AddRange(
                ConfiguracionIntegracion.Crear(
                    Guid.Parse("50000000-0000-0000-0000-000000000001"),
                    "DocDigital", TipoIntegracion.DocDigital,
                    "https://api.doc.digital.gob.cl", "sk_docdigital_test", activo: true),
                ConfiguracionIntegracion.Crear(
                    Guid.Parse("50000000-0000-0000-0000-000000000002"),
                    "FirmaGob", TipoIntegracion.FirmaGob,
                    "https://api.firma.digital.gob.cl", "sk_firmagob_test", activo: true),
                ConfiguracionIntegracion.Crear(
                    Guid.Parse("50000000-0000-0000-0000-000000000003"),
                    "SII", TipoIntegracion.SII,
                    "https://www.sii.cl", "sk_sii_test", activo: true),
                ConfiguracionIntegracion.Crear(
                    Guid.Parse("50000000-0000-0000-0000-000000000004"),
                    "Email", TipoIntegracion.Email,
                    string.Empty, string.Empty, activo: false)
            );
            await db.SaveChangesAsync();
        }

        if (await db.Departamentos.AnyAsync()) return;

        // Departamentos
        var depto1 = Departamento.Crear(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Oficina de Partes", "OFP");
        var depto2 = Departamento.Crear(Guid.Parse("10000000-0000-0000-0000-000000000002"), "Dirección de Operaciones", "DOP");
        var depto3 = Departamento.Crear(Guid.Parse("10000000-0000-0000-0000-000000000003"), "Recursos Humanos", "RRHH");

        db.Departamentos.AddRange(depto1, depto2, depto3);

        // RolId GUIDs (deterministic, matching the Rol seed above)
        var rolAdminId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        var rolUsuarioId = Guid.Parse("30000000-0000-0000-0000-000000000002");
        var rolOperadorId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        var rolRRHHId = Guid.Parse("30000000-0000-0000-0000-000000000007");
        var rolJefaturaId = Guid.Parse("30000000-0000-0000-0000-000000000008");

        // Usuarios — password "admin123" como hash simple para demo
        var adminPersonal = SePersonal.Crear(
            "admin",
            "Administrador Sistema",
            correo: "admin@docflow.cl");
        var admin = SeUsuari.Crear(
            Guid.Parse("20000000-0000-0000-0000-000000000001"),
            "admin",
            "admin123",
            rolAdminId,
            depto1.Id);
        admin.VincularPersonal(adminPersonal);

        var jperezPersonal = SePersonal.Crear(
            "jperez",
            "Juan Pérez González",
            correo: "jperez@docflow.cl");
        var jperez = SeUsuari.Crear(
            Guid.Parse("20000000-0000-0000-0000-000000000002"),
            "jperez",
            "admin123",
            rolUsuarioId,
            depto1.Id);
        jperez.VincularPersonal(jperezPersonal);

        var mrojasPersonal = SePersonal.Crear(
            "mrojas",
            "María Rojas Soto",
            correo: "mrojas@docflow.cl");
        var mrojas = SeUsuari.Crear(
            Guid.Parse("20000000-0000-0000-0000-000000000003"),
            "mrojas",
            "admin123",
            rolOperadorId,
            depto2.Id);
        mrojas.VincularPersonal(mrojasPersonal);

        var rruizPersonal = SePersonal.Crear(
            "rrhh",
            "Rocío Ruiz",
            correo: "rrhh@docflow.cl");
        var rruiz = SeUsuari.Crear(
            Guid.Parse("20000000-0000-0000-0000-000000000004"),
            "rrhh",
            "admin123",
            rolRRHHId,
            depto3.Id);
        rruiz.VincularPersonal(rruizPersonal);

        var jgomezPersonal = SePersonal.Crear(
            "jefatura",
            "Jefatura RRHH",
            correo: "jefatura@docflow.cl");
        var jgomez = SeUsuari.Crear(
            Guid.Parse("20000000-0000-0000-0000-000000000005"),
            "jefatura",
            "admin123",
            rolJefaturaId,
            depto3.Id);
        jgomez.VincularPersonal(jgomezPersonal);

        db.SePersonales.AddRange(adminPersonal, jperezPersonal, mrojasPersonal, rruizPersonal, jgomezPersonal);
        db.SeUsuaris.AddRange(admin, jperez, mrojas, rruiz, jgomez);
        await db.SaveChangesAsync();

        var documentos = new List<Documento>();

        // ══════════════════════════════════════════════
        // EXTERNOS — recibidos desde fuera de la organización
        // ══════════════════════════════════════════════

        // Pendiente (sin recibir)
        var extPend1 = Documento.Crear(Guid.NewGuid(), 1001, "OFI-2024-1001",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-1)), TipoFormato.OFI,
            "Ministerio de Salud", "Solicitud de informe técnico sobre pavimentación Av. Principal",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);

        var extPend2 = Documento.Crear(Guid.NewGuid(), 1002, "MEM-2024-1002",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), TipoFormato.MEM,
            "Contraloría Regional", "Requerimiento auditoría gastos operacionales Q3 2024",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);

        var extPend3 = Documento.Crear(Guid.NewGuid(), 1003, "CIR-2024-1003",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-3)), TipoFormato.CIR,
            "Gobernación Provincial", "Circular informativa sobre nuevas disposiciones legales",
            admin.Id, jperez.Id, null, esExterno: true);

        // Recibido
        var extRec1 = Documento.Crear(Guid.NewGuid(), 1010, "INF-2024-1010",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-5)), TipoFormato.INF,
            "Dirección de Obras", "Informe de fiscalización obras menores sector norte",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        extRec1.Recibir();

        var extRec2 = Documento.Crear(Guid.NewGuid(), 1011, "RES-2024-1011",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-6)), TipoFormato.RES,
            "SEREMI Educación", "Resolución de aprobación de presupuesto anual 2024",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        extRec2.Recibir();

        var extRec3 = Documento.Crear(Guid.NewGuid(), 1012, "OFI-2024-1012",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-7)), TipoFormato.OFI,
            "Juzgado de Letras", "Notificación judicial causa rol N° 12.345-2024",
            admin.Id, jperez.Id, depto3.Id, esExterno: true);
        extRec3.Recibir();

        // En Proceso
        var extProc1 = Documento.Crear(Guid.NewGuid(), 1020, "REC-2024-1020",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-9)), TipoFormato.REC,
            "Municipalidad de Santiago", "Acta convenio colaboración interinstitucional 2024",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        extProc1.Recibir();

        var extProc2 = Documento.Crear(Guid.NewGuid(), 1021, "INF-2024-1021",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-10)), TipoFormato.INF,
            "Subdere", "Informe técnico financiamiento proyectos rurales 2024",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        extProc2.Recibir();

        // Firmado
        var extFirm1 = Documento.Crear(Guid.NewGuid(), 1030, "OFI-2024-1030",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-12)), TipoFormato.OFI,
            "Ministerio del Interior", "Decreto de nombramiento de personal contrata",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        extFirm1.Recibir();
        extFirm1.Firmar();

        var extFirm2 = Documento.Crear(Guid.NewGuid(), 1031, "RES-2024-1031",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-14)), TipoFormato.RES,
            "SEREMI Vivienda", "Resolución aprobación proyecto habitacional sector sur",
            admin.Id, jperez.Id, depto3.Id, esExterno: true);
        extFirm2.Recibir();
        extFirm2.Firmar();

        // ══════════════════════════════════════════════
        // EXTERNOS — despachados al exterior
        // ══════════════════════════════════════════════

        var extDesp1 = Documento.Crear(Guid.NewGuid(), 1040, "INF-2024-1040",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-15)), TipoFormato.INF,
            "Subdere", "Informe auditoría interna primer semestre 2024",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        extDesp1.Recibir();
        extDesp1.Firmar();
        extDesp1.Despachar();

        var extDesp2 = Documento.Crear(Guid.NewGuid(), 1041, "OFI-2024-1041",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-18)), TipoFormato.OFI,
            "Contraloría Regional", "Respuesta formal a requerimiento de antecedentes N° 874",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        extDesp2.Recibir();
        extDesp2.Firmar();
        extDesp2.Despachar();

        var extDesp3 = Documento.Crear(Guid.NewGuid(), 1042, "MEM-2024-1042",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-20)), TipoFormato.MEM,
            "Gobernación Provincial", "Memoria anual actividades Oficina de Partes 2023",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        extDesp3.Recibir();
        extDesp3.Firmar();
        extDesp3.Despachar();

        // ══════════════════════════════════════════════
        // INTERNOS — circulan dentro de la organización
        // ══════════════════════════════════════════════

        // Pendiente (sin recibir)
        var intPend1 = Documento.Crear(Guid.NewGuid(), 2001, "MEM-2024-2001",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-1)), TipoFormato.MEM,
            string.Empty, "Solicitud dotación personal temporada alta — circular interna",
            mrojas.Id, jperez.Id, depto1.Id, esExterno: false);

        var intPend2 = Documento.Crear(Guid.NewGuid(), 2002, "CIR-2024-2002",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), TipoFormato.CIR,
            string.Empty, "Circular interna procedimientos nuevos sistema de gestión documental",
            admin.Id, jperez.Id, depto2.Id, esExterno: false);

        // Recibido
        var intRec1 = Documento.Crear(Guid.NewGuid(), 2010, "OFI-2024-2010",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-4)), TipoFormato.OFI,
            string.Empty, "Derivación expediente N° 4521 para revisión y firma",
            admin.Id, jperez.Id, depto2.Id, esExterno: false);
        intRec1.Recibir();

        var intRec2 = Documento.Crear(Guid.NewGuid(), 2011, "INF-2024-2011",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-5)), TipoFormato.INF,
            string.Empty, "Informe interno avance plan de mejora continua RRHH",
            mrojas.Id, jperez.Id, depto3.Id, esExterno: false);
        intRec2.Recibir();

        // En Proceso
        var intProc1 = Documento.Crear(Guid.NewGuid(), 2020, "RES-2024-2020",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-8)), TipoFormato.RES,
            string.Empty, "Resolución interna aprobación horas extra personal contrata",
            mrojas.Id, jperez.Id, depto3.Id, esExterno: false);
        intProc1.Recibir();

        // Firmado
        var intFirm1 = Documento.Crear(Guid.NewGuid(), 2030, "OFI-2024-2030",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-11)), TipoFormato.OFI,
            string.Empty, "Oficio interno solicitud traslado de oficina sector administrativo",
            admin.Id, jperez.Id, depto1.Id, esExterno: false);
        intFirm1.Recibir();
        intFirm1.Firmar();

        // Despachado
        var intDesp1 = Documento.Crear(Guid.NewGuid(), 2040, "MEM-2024-2040",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-16)), TipoFormato.MEM,
            string.Empty, "Memorándum aprobación presupuesto capacitaciones anuales",
            admin.Id, jperez.Id, depto2.Id, esExterno: false);
        intDesp1.Recibir();
        intDesp1.Firmar();
        intDesp1.Despachar();

        // ══════════════════════════════════════════════
        // EN EDICIÓN (EnProceso) y FIRMADO — 10 mezclados
        // ══════════════════════════════════════════════

        var ed1 = Documento.Crear(Guid.NewGuid(), 3001, "RES-2024-3001",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-3)), TipoFormato.RES,
            "Dirección de Obras", "Resolución modificación convenio obras viales sector poniente",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        ed1.Recibir(); ed1.IniciarProceso();

        var ed2 = Documento.Crear(Guid.NewGuid(), 3002, "INF-2024-3002",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-4)), TipoFormato.INF,
            string.Empty, "Informe borrador evaluación desempeño personal planta 2024",
            mrojas.Id, jperez.Id, depto3.Id, esExterno: false);
        ed2.Recibir(); ed2.IniciarProceso();

        var ed3 = Documento.Crear(Guid.NewGuid(), 3003, "OFI-2024-3003",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-5)), TipoFormato.OFI,
            "SEREMI Salud", "Oficio respuesta protocolo sanitario instalaciones municipales",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        ed3.Recibir(); ed3.IniciarProceso();

        var ed4 = Documento.Crear(Guid.NewGuid(), 3004, "MEM-2024-3004",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), TipoFormato.MEM,
            string.Empty, "Memorándum borrador aprobación compra equipos tecnológicos",
            mrojas.Id, jperez.Id, depto2.Id, esExterno: false);
        ed4.Recibir(); ed4.IniciarProceso();

        var ed5 = Documento.Crear(Guid.NewGuid(), 3005, "CIR-2024-3005",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-6)), TipoFormato.CIR,
            "Contraloría Regional", "Circular revisión procesos de contratación menor cuantía",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        ed5.Recibir(); ed5.IniciarProceso();

        var firm1 = Documento.Crear(Guid.NewGuid(), 3006, "OFI-2024-3006",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-7)), TipoFormato.OFI,
            "Gobernación Provincial", "Oficio respuesta solicitud traslado maquinaria pesada",
            admin.Id, jperez.Id, depto1.Id, esExterno: true);
        firm1.Recibir(); firm1.Firmar();

        var firm2 = Documento.Crear(Guid.NewGuid(), 3007, "RES-2024-3007",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-8)), TipoFormato.RES,
            string.Empty, "Resolución interna asignación comisión de servicio funcionario",
            admin.Id, jperez.Id, depto3.Id, esExterno: false);
        firm2.Recibir(); firm2.Firmar();

        var firm3 = Documento.Crear(Guid.NewGuid(), 3008, "INF-2024-3008",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-9)), TipoFormato.INF,
            "Registro Civil", "Informe estadístico documentación ciudadana primer trimestre",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        firm3.Recibir(); firm3.Firmar();

        var firm4 = Documento.Crear(Guid.NewGuid(), 3009, "MEM-2024-3009",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-10)), TipoFormato.MEM,
            string.Empty, "Memorándum firmado autorización contratación servicios consultoría",
            mrojas.Id, jperez.Id, depto1.Id, esExterno: false);
        firm4.Recibir(); firm4.Firmar();

        var firm5 = Documento.Crear(Guid.NewGuid(), 3010, "ORD-2024-3010",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-11)), TipoFormato.ORD,
            "Ministerio de Hacienda", "Orden de servicio transferencia fondos programa social",
            admin.Id, jperez.Id, depto2.Id, esExterno: true);
        firm5.Recibir(); firm5.Firmar();

        documentos.AddRange([
            extPend1, extPend2, extPend3,
            extRec1, extRec2, extRec3,
            extProc1, extProc2,
            extFirm1, extFirm2,
            extDesp1, extDesp2, extDesp3,
            intPend1, intPend2,
            intRec1, intRec2,
            intProc1,
            intFirm1,
            intDesp1,
            ed1, ed2, ed3, ed4, ed5,
            firm1, firm2, firm3, firm4, firm5,
        ]);
        db.Documentos.AddRange(documentos);

        // Indicadores: adjuntos con PDF de prueba embebido
        var pdf1 = GenerarPdfPrueba("Solicitud Informe Técnico — Ministerio de Salud");
        var pdf2 = GenerarPdfPrueba("Informe Fiscalización Obras Norte");
        var pdf3 = GenerarPdfPrueba("Expediente N° 4521 — Derivación");
        var pdf4 = GenerarPdfPrueba("Oficio Traslado de Oficina");

        db.Adjuntos.Add(Adjunto.Crear(extPend1.Id, "informe_tecnico.pdf", "/files/informe.pdf", pdf1.Length, pdf1));
        db.Adjuntos.Add(Adjunto.Crear(extRec1.Id, "fiscalizacion_norte.pdf", "/files/fisc.pdf", pdf2.Length, pdf2));
        db.Adjuntos.Add(Adjunto.Crear(extFirm1.Id, "decreto_nombramiento.pdf", "/files/decreto.pdf", pdf1.Length, pdf1));
        db.Adjuntos.Add(Adjunto.Crear(extDesp1.Id, "auditoria_s1.pdf", "/files/auditoria.pdf", pdf2.Length, pdf2));
        db.Adjuntos.Add(Adjunto.Crear(intRec1.Id, "expediente_4521.pdf", "/files/exp4521.pdf", pdf3.Length, pdf3));
        db.Adjuntos.Add(Adjunto.Crear(intFirm1.Id, "traslado_oficio.pdf", "/files/traslado.pdf", pdf4.Length, pdf4));

        db.Observaciones.Add(Observacion.Crear(extPend1.Id, admin.Id, "Revisar con urgencia antes del viernes."));
        db.Observaciones.Add(Observacion.Crear(extPend2.Id, jperez.Id, "Pendiente firma del director."));
        db.Observaciones.Add(Observacion.Crear(extFirm1.Id, admin.Id, "Firmado por el director el 05/05/2024."));
        db.Observaciones.Add(Observacion.Crear(intPend1.Id, mrojas.Id, "Urgente — responder antes del lunes."));
        db.Observaciones.Add(Observacion.Crear(intRec1.Id, admin.Id, "Coordinar con Dirección de Operaciones."));

        db.Tareas.Add(Tarea.Crear(extPend1.Id, "Coordinar con SEREMI respuesta formal", admin.Id));
        db.Tareas.Add(Tarea.Crear(extRec1.Id, "Preparar informe complementario", admin.Id));
        db.Tareas.Add(Tarea.Crear(extPend3.Id, "Revisar circular con asesoría jurídica", admin.Id));
        db.Tareas.Add(Tarea.Crear(intRec1.Id, "Revisar expediente y preparar respuesta", admin.Id));
        db.Tareas.Add(Tarea.Crear(intPend2.Id, "Difundir circular al equipo de trabajo", admin.Id));

        await db.SaveChangesAsync();

        // ══════════════════════════════════════════════
        // 120 registros adicionales para pruebas de paginación
        // ══════════════════════════════════════════════
        await SeedMasivo(db, jperez.Id, admin.Id, mrojas.Id, depto1.Id, depto2.Id, depto3.Id);
    }

    private static async Task SeedMasivo(
        DocFlowDbContext db,
        Guid jperezId, Guid adminId, Guid mrojasId,
        Guid depto1Id, Guid depto2Id, Guid depto3Id)
    {
        var rnd = new Random(99);

        var remitentesExt = new[]
        {
            "Ministerio de Salud", "Contraloría Regional", "Gobernación Provincial",
            "Dirección de Obras", "Juzgado de Letras", "SEREMI Educación",
            "Municipalidad de Santiago", "Subdere", "Ministerio del Interior",
            "SEREMI Vivienda", "Servicio de Impuestos Internos", "Registro Civil",
        };

        var materiasExt = new[]
        {
            "Solicitud de antecedentes técnicos expediente N° {n}",
            "Requerimiento de información presupuestaria período 2024",
            "Oficio de respuesta a consulta ciudadana OIRS folio {n}",
            "Notificación resolución administrativa N° {n}-2024",
            "Informe de fiscalización visita terreno sector {n}",
            "Circular sobre actualización normativa vigente",
            "Decreto exento N° {n} nombramiento personal",
            "Memorándum coordinación interinstitucional",
            "Resolución aprobación proyecto código {n}",
            "Acta reunión técnica ordinaria mes {n}",
        };

        var materiasInt = new[]
        {
            "Derivación interna expediente Nro. {n} para firma",
            "Circular interna sobre procedimientos administrativos",
            "Solicitud de visto bueno resolución {n}",
            "Informe de avance proyecto interno área {n}",
            "Memorándum coordinación entre unidades departamento",
            "Oficio interno traslado antecedentes solicitud {n}",
            "Nota interna autorización gastos operacionales",
        };

        var formatos = new[] { TipoFormato.OFI, TipoFormato.MEM, TipoFormato.REC, TipoFormato.CIR, TipoFormato.INF, TipoFormato.RES, TipoFormato.DES };
        var estados = new[] { EstadoDocumento.Pendiente, EstadoDocumento.Recibido, EstadoDocumento.EnProceso, EstadoDocumento.Firmado, EstadoDocumento.Despachado };
        var deptos = new[] { depto1Id, depto2Id, depto3Id, (Guid?)null };
        var creadores = new[] { adminId, mrojasId };

        var bulk = new List<Documento>();

        for (int i = 0; i < 120; i++)
        {
            bool esExterno = rnd.Next(2) == 0;
            var formato = formatos[rnd.Next(formatos.Length)];
            var estadoTarget = estados[rnd.Next(estados.Length)];
            var depto = deptos[rnd.Next(deptos.Length)];
            var creador = esExterno ? creadores[rnd.Next(creadores.Length)] : creadores[rnd.Next(creadores.Length)];
            var fecha = DateOnly.FromDateTime(DateTime.Today.AddDays(-rnd.Next(1, 90)));
            int correlativo = 5000 + i;
            string numero = $"{formato}-2024-{correlativo}";

            string plantilla = esExterno
                ? materiasExt[rnd.Next(materiasExt.Length)]
                : materiasInt[rnd.Next(materiasInt.Length)];
            string materia = plantilla.Replace("{n}", correlativo.ToString());

            string remitente = esExterno ? remitentesExt[rnd.Next(remitentesExt.Length)] : string.Empty;

            var doc = Documento.Crear(
                Guid.NewGuid(), correlativo, numero, fecha,
                formato, remitente, materia,
                creador, jperezId, depto, esExterno);

            // Aplicar transiciones de estado
            if (estadoTarget >= EstadoDocumento.Recibido)   doc.Recibir();
            if (estadoTarget >= EstadoDocumento.Firmado)    doc.Firmar();
            if (estadoTarget == EstadoDocumento.Despachado) doc.Despachar();

            bulk.Add(doc);
        }

        db.Documentos.AddRange(bulk);
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Deterministic GUID from sequential long (namespace-based, collision-safe).
    /// </summary>
    private static Guid GuidFromLong(long value)
    {
        var buf = new byte[16];
        BitConverter.GetBytes(value).CopyTo(buf, 0);
        buf[8] = (byte)(value >> 56);
        buf[9] = (byte)(value >> 48);
        buf[10] = (byte)(value >> 40);
        buf[11] = (byte)(value >> 32);
        buf[12] = 0xa0; // fixed nibble for variant
        buf[13] = 0xb0;
        buf[14] = 0xc0;
        buf[15] = 0xd0;
        return new Guid(buf);
    }

    private static byte[] GenerarPdfPrueba(string titulo)
    {
        var enc = System.Text.Encoding.Latin1;
        var tituloEscapado = titulo.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        var streamContent = $"BT /F1 14 Tf 50 750 Td ({tituloEscapado}) Tj ET\n";
        var streamLen = enc.GetByteCount(streamContent);

        var objs = new[]
        {
            "1 0 obj\n<</Type/Catalog/Pages 2 0 R>>\nendobj\n",
            "2 0 obj\n<</Type/Pages/Kids[3 0 R]/Count 1>>\nendobj\n",
            "3 0 obj\n<</Type/Page/Parent 2 0 R/MediaBox[0 0 595 842]/Resources<</Font<</F1 4 0 R>>>>/Contents 5 0 R>>\nendobj\n",
            "4 0 obj\n<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>\nendobj\n",
            $"5 0 obj\n<</Length {streamLen}>>\nstream\n{streamContent}endstream\nendobj\n",
        };

        const string header = "%PDF-1.4\n";
        var offsets = new long[objs.Length];
        var pos = (long)enc.GetByteCount(header);
        for (int i = 0; i < objs.Length; i++)
        {
            offsets[i] = pos;
            pos += enc.GetByteCount(objs[i]);
        }
        var xrefPos = pos;

        var sb = new System.Text.StringBuilder();
        sb.Append(header);
        foreach (var o in objs) sb.Append(o);
        sb.Append($"xref\n0 {objs.Length + 1}\n");
        sb.Append("0000000000 65535 f \n");
        foreach (var off in offsets) sb.Append($"{off:D10} 00000 n \n");
        sb.Append($"trailer\n<</Size {objs.Length + 1}/Root 1 0 R>>\nstartxref\n{xrefPos}\n%%EOF\n");

        return enc.GetBytes(sb.ToString());
    }
}
