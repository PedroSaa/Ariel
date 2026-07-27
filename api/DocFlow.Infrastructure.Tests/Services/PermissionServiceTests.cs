using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class PermissionServiceTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"PermissionServiceTest_{Guid.NewGuid()}")
            .Options;
        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task UserHasPermissionAsync_UserHasPermission_ReturnsTrue()
    {
        // Arrange
        using var db = CreateDbContext();
        var permiso = new Permiso(Guid.NewGuid(), "admin.usuarios.ver", "Ver usuarios", "admin");
        var rol = new Rol(Guid.NewGuid(), "Administrador", null);
        var userId = Guid.NewGuid();
        var personal = SePersonal.Crear($"adminuser{Guid.NewGuid():N}"[..25], "Admin User", correo: "admin@test.cl");
        var usuari = SeUsuari.Crear(userId, personal.Usucod, "hash", rol.Id);
        usuari.VincularPersonal(personal);

        db.CatalogoPermisos.Add(permiso);
        db.Roles.Add(rol);
        db.RolesPermisos.Add(new RolPermiso(rol.Id, permiso.Id));
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuari);
        await db.SaveChangesAsync();

        var sut = new PermissionService(new SeUsuariRepository(db), new RolRepository(db));

        // Act
        var result = await sut.UserHasPermissionAsync(userId, "admin.usuarios.ver");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task UserHasPermissionAsync_UserLacksPermission_ReturnsFalse()
    {
        // Arrange
        using var db = CreateDbContext();
        var permiso1 = new Permiso(Guid.NewGuid(), "bandeja.ver", "Ver bandeja", "bandeja");
        var permiso2 = new Permiso(Guid.NewGuid(), "admin.usuarios.ver", "Ver usuarios", "admin");
        var rol = new Rol(Guid.NewGuid(), "Usuario", null);
        var userId = Guid.NewGuid();
        var personal = SePersonal.Crear($"regularuser{Guid.NewGuid():N}"[..25], "Regular User", correo: "user@test.cl");
        var usuari = SeUsuari.Crear(userId, personal.Usucod, "hash", rol.Id);
        usuari.VincularPersonal(personal);

        db.CatalogoPermisos.AddRange(permiso1, permiso2);
        db.Roles.Add(rol);
        db.RolesPermisos.Add(new RolPermiso(rol.Id, permiso1.Id)); // only bandeja.ver
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuari);
        await db.SaveChangesAsync();

        var sut = new PermissionService(new SeUsuariRepository(db), new RolRepository(db));

        // Act
        var result = await sut.UserHasPermissionAsync(userId, "admin.usuarios.ver");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task UserHasPermissionAsync_UserHasNoRol_ReturnsFalse()
    {
        // Arrange
        using var db = CreateDbContext();
        var userId = Guid.NewGuid();
        var personal = SePersonal.Crear($"noroleuser{Guid.NewGuid():N}"[..25], "No Role User", correo: "norole@test.cl");
        var usuari = SeUsuari.Crear(userId, personal.Usucod, "hash", rolId: null);
        usuari.VincularPersonal(personal);

        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuari);
        await db.SaveChangesAsync();

        var sut = new PermissionService(new SeUsuariRepository(db), new RolRepository(db));

        // Act
        var result = await sut.UserHasPermissionAsync(userId, "admin.usuarios.ver");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task UserHasPermissionAsync_UserNotFound_ReturnsFalse()
    {
        // Arrange
        using var db = CreateDbContext();
        var sut = new PermissionService(new SeUsuariRepository(db), new RolRepository(db));

        // Act
        var result = await sut.UserHasPermissionAsync(Guid.NewGuid(), "admin.usuarios.ver");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task UserHasPermissionAsync_CachesRolPermissionsWithinSameInstance()
    {
        // Arrange
        using var db = CreateDbContext();
        var permiso = new Permiso(Guid.NewGuid(), "admin.usuarios.ver", "Ver usuarios", "admin");
        var rol = new Rol(Guid.NewGuid(), "Administrador", null);
        var userId = Guid.NewGuid();
        var personal = SePersonal.Crear($"adminuser2{Guid.NewGuid():N}"[..25], "Admin User", correo: "admin@test.cl");
        var usuari = SeUsuari.Crear(userId, personal.Usucod, "hash", rol.Id);
        usuari.VincularPersonal(personal);

        db.CatalogoPermisos.Add(permiso);
        db.Roles.Add(rol);
        db.RolesPermisos.Add(new RolPermiso(rol.Id, permiso.Id));
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuari);
        await db.SaveChangesAsync();

        var sut = new PermissionService(new SeUsuariRepository(db), new RolRepository(db));

        // Act
        var result1 = await sut.UserHasPermissionAsync(userId, "admin.usuarios.ver");
        var result2 = await sut.UserHasPermissionAsync(userId, "documentos.crear");

        // Assert
        result1.Should().BeTrue();
        result2.Should().BeFalse();
    }

    [Theory]
    [InlineData("admin.configuracion", "admin.config.ver")]
    [InlineData("admin.respaldos", "admin.respaldos.ver")]
    public async Task UserHasPermissionAsync_ResolvesLegacyAliasesAgainstCanonicalPermissions(string requestedPermission, string canonicalPermission)
    {
        // Arrange
        using var db = CreateDbContext();
        var permiso = new Permiso(Guid.NewGuid(), canonicalPermission, "Canonical permission", "admin");
        var rol = new Rol(Guid.NewGuid(), "Administrador", null);
        var userId = Guid.NewGuid();
        var personal = SePersonal.Crear($"adminuser3{Guid.NewGuid():N}"[..25], "Admin User", correo: "admin@test.cl");
        var usuari = SeUsuari.Crear(userId, personal.Usucod, "hash", rol.Id);
        usuari.VincularPersonal(personal);

        db.CatalogoPermisos.Add(permiso);
        db.Roles.Add(rol);
        db.RolesPermisos.Add(new RolPermiso(rol.Id, permiso.Id));
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuari);
        await db.SaveChangesAsync();

        var sut = new PermissionService(new SeUsuariRepository(db), new RolRepository(db));

        // Act
        var result = await sut.UserHasPermissionAsync(userId, requestedPermission);

        // Assert
        result.Should().BeTrue();
    }
}
