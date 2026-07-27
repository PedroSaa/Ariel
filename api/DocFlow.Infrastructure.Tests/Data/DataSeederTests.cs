using DocFlow.Domain.Entities;
using DocFlow.Domain.Authorization;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Data;

public class DataSeederTests
{
    private static DbContextOptions<DocFlowDbContext> CreateInMemoryOptions()
    {
        return new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"DataSeederTest_{Guid.NewGuid()}")
            .Options;
    }

    /// <summary>
    /// Seeds the base permissions (same IDs as DataSeeder) so the Rol+RolPermiso
    /// section can reference them without re-guarding.
    /// </summary>
    private static void SeedCatalogoPermisos(DocFlowDbContext db)
    {
        db.CatalogoPermisos.AddRange(new[]
        {
            // Bandeja (7)
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000001"), "bandeja.ver", "Ver bandeja", "bandeja"),
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000002"), "bandeja.recibir", "Recibir", "bandeja"),
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000003"), "bandeja.derivar", "Derivar", "bandeja"),
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000004"), "bandeja.reenviar", "Reenviar", "bandeja"),
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000005"), "bandeja.devolver", "Devolver", "bandeja"),
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000006"), "bandeja.archivar", "Archivar", "bandeja"),
            new Permiso(Guid.Parse("a1000000-0000-0000-0000-000000000007"), "bandeja.anular", "Anular", "bandeja"),
            // Documentos (5)
            new Permiso(Guid.Parse("a2000000-0000-0000-0000-000000000001"), "documentos.crear", "Crear docs", "documentos"),
            new Permiso(Guid.Parse("a2000000-0000-0000-0000-000000000002"), "documentos.editar", "Editar docs", "documentos"),
            new Permiso(Guid.Parse("a2000000-0000-0000-0000-000000000003"), "documentos.eliminar", "Eliminar docs", "documentos"),
            new Permiso(Guid.Parse("a2000000-0000-0000-0000-000000000004"), "documentos.firmar", "Firmar docs", "documentos"),
            new Permiso(Guid.Parse("a2000000-0000-0000-0000-000000000005"), "documentos.ver", "Ver docs", "documentos"),
            // Main modules (7)
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000001"), "despacho.ver", "Ver despacho", "despacho"),
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000002"), "expedientes.ver", "Ver expedientes", "expedientes"),
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000003"), "archivadores.ver", "Ver archivadores", "archivadores"),
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000004"), "proveedores.ver", "Ver proveedores", "proveedores"),
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000005"), "facturas.ver", "Ver facturas", "facturas"),
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000006"), "firmas.ver", "Ver firma", "firmas"),
            new Permiso(Guid.Parse("a2100000-0000-0000-0000-000000000007"), "oirs.ver", "Ver OIRS", "oirs"),
            // Admin (15)
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000001"), "admin.usuarios.ver", "Ver usuarios", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000002"), "admin.usuarios.crear", "Crear usuarios", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000003"), "admin.usuarios.editar", "Editar usuarios", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000004"), "admin.usuarios.desactivar", "Desactivar", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000005"), "admin.usuarios.reset-password", "Reset pass", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000006"), "admin.roles.ver", "Ver roles", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000007"), "admin.roles.crear", "Crear roles", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000008"), "admin.roles.editar", "Editar roles", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000009"), "admin.roles.eliminar", "Eliminar roles", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-00000000000a"), "admin.roles.permisos", "Gest permisos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-00000000000b"), "admin.departamentos", "Departs", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-00000000000c"), "admin.configuracion", "Config", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-00000000000d"), "admin.integraciones", "Integraciones", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-00000000000e"), "admin.auditoria.ver", "Auditar", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-00000000000f"), "admin.respaldos", "Respaldos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000020"), "admin.catalogos", "Catálogos", "admin"),
            // Admin dot-notation (10) — aligned with frontend conventions
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000010"), "admin.usuarios.activar", "Activar usuarios", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000011"), "admin.departamentos.ver", "Ver departamentos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000012"), "admin.departamentos.editar", "Editar departamentos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000013"), "admin.config.ver", "Ver config", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000014"), "admin.config.editar", "Editar config", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000015"), "admin.integraciones.ver", "Ver integraciones", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000016"), "admin.integraciones.editar", "Editar integraciones", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000017"), "admin.respaldos.crear", "Crear respaldos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000018"), "admin.respaldos.ver", "Ver respaldos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000019"), "admin.respaldos.editar", "Editar respaldos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000021"), "admin.catalogos.ver", "Ver catálogos", "admin"),
            new Permiso(Guid.Parse("a3000000-0000-0000-0000-000000000022"), "admin.catalogos.editar", "Editar catálogos", "admin"),
            // Reportes (2)
            new Permiso(Guid.Parse("a4000000-0000-0000-0000-000000000001"), "reportes.generar", "Generar reptes", "reportes"),
            new Permiso(Guid.Parse("a4000000-0000-0000-0000-000000000002"), "reportes.programar", "Programar reptes", "reportes"),
            // RRHH/Marcajes (2)
            new Permiso(Guid.Parse("a5000000-0000-0000-0000-000000000001"), "rrhh.gestionar", "RRHH", "rrhh"),
            new Permiso(Guid.Parse("a5000000-0000-0000-0000-000000000002"), "marcajes.revisar-equipo", "Rev marcajes", "marcajes"),
        });
        db.SaveChanges();
    }

    [Fact]
    public async Task SeedAsync_Creates8RolEntities()
    {
        // Arrange
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        // Act
        await DataSeeder.SeedAsync(db);

        // Assert — 8 roles matching the RolUsuario enum
        var roles = await db.Roles.OrderBy(r => r.Nombre).ToListAsync();
        roles.Should().HaveCount(8);
        roles.Select(r => r.Nombre).Should().BeEquivalentTo(new[]
        {
            "Administrador", "Firmante", "Jefatura",
            "MinistroDeFe", "Operador", "RRHH",
            "Receptor", "Usuario"
        });
    }

    [Fact]
    public async Task SeedAsync_AssignsStableCodigoSistemaAndMandatoryMfaKeys()
    {
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        await DataSeeder.SeedAsync(db);

        var admin = await db.Roles.SingleAsync(r => r.Nombre == "Administrador");
        admin.CodigoSistema.Should().Be(RoleCodes.Administrador);

        var user = await db.Roles.SingleAsync(r => r.Nombre == "Usuario");
        user.CodigoSistema.Should().Be(RoleCodes.Usuario);

        var keys = await db.ConfiguracionesSistema
            .Where(x => x.Clave == "RequireMfaAdministradores" || x.Clave == "RequireMfaOtrosUsuarios")
            .ToListAsync();

        keys.Should().HaveCount(2);
        keys.Should().OnlyContain(x => x.Valor == "false");
    }

    [Fact]
    public async Task SeedAsync_AssignsRolPermiso_ForAdministrador()
    {
        // Arrange
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        // Act
        await DataSeeder.SeedAsync(db);

            // Assert — Administrador has all 58 permissions (7 bandeja + 5 docs + 7 modules + 6 module actions + 29 admin + 2 reportes + 2 rrhh)
        var adminRol = await db.Roles.FirstAsync(r => r.Nombre == "Administrador");
        var adminPermisos = await db.RolesPermisos
            .Where(rp => rp.RolId == adminRol.Id)
            .Include(rp => rp.Permiso)
            .ToListAsync();

        // Administrador should have ALL 58 permissions
        adminPermisos.Should().HaveCount(58);
    }

    [Fact]
    public async Task SeedAsync_AssignsRolPermiso_ForOperador()
    {
        // Arrange
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        // Act
        await DataSeeder.SeedAsync(db);

        // Assert — Operador has bandeja.* + documentos.(crear,editar,eliminar,ver) + main modules = 7+4+7 = 18
        var operadorRol = await db.Roles.FirstAsync(r => r.Nombre == "Operador");
        var operadorPermisos = await db.RolesPermisos
            .Where(rp => rp.RolId == operadorRol.Id)
            .Include(rp => rp.Permiso)
            .ToListAsync();

        operadorPermisos.Should().HaveCount(18);
        operadorPermisos.Select(rp => rp.Permiso.Nombre).Should().AllSatisfy(n =>
        {
            n.Should().Match(p => p.StartsWith("bandeja.") || p.StartsWith("documentos.") ||
                                 p.StartsWith("despacho.") || p.StartsWith("expedientes.") ||
                                 p.StartsWith("archivadores.") || p.StartsWith("proveedores.") ||
                                 p.StartsWith("facturas.") || p.StartsWith("firmas.") ||
                                 p.StartsWith("oirs."));
        });
        operadorPermisos.Select(rp => rp.Permiso.Nombre).Should().NotContain("documentos.firmar");
    }

    [Fact]
    public async Task SeedAsync_AssignsRolPermiso_ForMinistroDeFe()
    {
        // Arrange
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        // Act
        await DataSeeder.SeedAsync(db);

        // Assert — MinistroDeFe has bandeja.ver + documentos.firmar + documentos.ver + main modules + firmas.gestionar = 11
        var mdfRol = await db.Roles.FirstAsync(r => r.Nombre == "MinistroDeFe");
        var mdfPermisos = await db.RolesPermisos
            .Where(rp => rp.RolId == mdfRol.Id)
            .Include(rp => rp.Permiso)
            .ToListAsync();

        mdfPermisos.Should().HaveCount(11);
        mdfPermisos.Select(rp => rp.Permiso.Nombre).Should().Contain(new[]
        {
            "bandeja.ver", "documentos.firmar", "documentos.ver",
            "despacho.ver", "expedientes.ver", "archivadores.ver",
            "proveedores.ver", "facturas.ver", "firmas.ver", "oirs.ver", "firmas.gestionar"
        });
    }

    [Fact]
    public async Task SeedAsync_SeedUsersHaveRolId()
    {
        // Arrange
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        // Act
        await DataSeeder.SeedAsync(db);

        // Assert — all 5 seed users have non-null RolId
        var usuarios = await db.SeUsuaris.ToListAsync();
        usuarios.Count.Should().BeGreaterThanOrEqualTo(5);
        usuarios.Should().AllSatisfy(u => u.RolId.Should().NotBeNull());
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        // Arrange
        using var db = new DocFlowDbContext(CreateInMemoryOptions());
        SeedCatalogoPermisos(db);

        // Act — run seed twice
        await DataSeeder.SeedAsync(db);
        await DataSeeder.SeedAsync(db);

        // Assert — still 8 roles (guarded)
        var roles = await db.Roles.ToListAsync();
        roles.Should().HaveCount(8);
    }
}
