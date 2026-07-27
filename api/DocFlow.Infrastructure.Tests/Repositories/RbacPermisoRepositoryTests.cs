using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class RbacPermisoRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"RbacPermisoRepoTest_{Guid.NewGuid()}")
            .Options;
        return new DocFlowDbContext(options);
    }

    private static async Task SeedTestData(DocFlowDbContext context)
    {
        var permiso1 = new Permiso(Guid.NewGuid(), "bandeja.ver", "Ver bandeja", "bandeja");
        var permiso2 = new Permiso(Guid.NewGuid(), "documentos.crear", "Crear documentos", "documentos");
        context.CatalogoPermisos.AddRange(permiso1, permiso2);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllPermissions()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedTestData(context);
        var repo = new RbacPermisoRepository(context);

        // Act
        var result = await repo.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_EmptyTable_ReturnsEmptyList()
    {
        // Arrange
        using var context = CreateDbContext();
        var repo = new RbacPermisoRepository(context);

        // Act
        var result = await repo.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsPermiso()
    {
        // Arrange
        using var context = CreateDbContext();
        var permiso = new Permiso(Guid.NewGuid(), "test.permiso", null, "test");
        context.CatalogoPermisos.Add(permiso);
        await context.SaveChangesAsync();
        var repo = new RbacPermisoRepository(context);

        // Act
        var result = await repo.GetByIdAsync(permiso.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(permiso.Id);
        result.Nombre.Should().Be("test.permiso");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        // Arrange
        using var context = CreateDbContext();
        var repo = new RbacPermisoRepository(context);

        // Act
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByRolIdAsync_ReturnsPermissionsForRole()
    {
        // Arrange
        using var context = CreateDbContext();
        var permiso1 = new Permiso(Guid.NewGuid(), "rol.permiso1", null, "test");
        var permiso2 = new Permiso(Guid.NewGuid(), "rol.permiso2", null, "test");
        var permiso3 = new Permiso(Guid.NewGuid(), "rol.permiso3", null, "test");
        var rol = new Rol(Guid.NewGuid(), "TestRol", null);
        context.CatalogoPermisos.AddRange(permiso1, permiso2, permiso3);
        context.Roles.Add(rol);
        context.RolesPermisos.Add(new RolPermiso(rol.Id, permiso1.Id));
        context.RolesPermisos.Add(new RolPermiso(rol.Id, permiso2.Id));
        await context.SaveChangesAsync();
        var repo = new RbacPermisoRepository(context);

        // Act
        var result = await repo.GetByRolIdAsync(rol.Id);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(p => p.Id == permiso1.Id);
        result.Should().Contain(p => p.Id == permiso2.Id);
        result.Should().NotContain(p => p.Id == permiso3.Id);
    }

    [Fact]
    public async Task UpdateRolPermisosAsync_ReplacesAllPermissions()
    {
        // Arrange
        using var context = CreateDbContext();
        var permiso1 = new Permiso(Guid.NewGuid(), "p1", null, "g1");
        var permiso2 = new Permiso(Guid.NewGuid(), "p2", null, "g1");
        var permiso3 = new Permiso(Guid.NewGuid(), "p3", null, "g1");
        var rol = new Rol(Guid.NewGuid(), "TestRol", null);
        context.CatalogoPermisos.AddRange(permiso1, permiso2, permiso3);
        context.Roles.Add(rol);
        context.RolesPermisos.Add(new RolPermiso(rol.Id, permiso1.Id));
        context.RolesPermisos.Add(new RolPermiso(rol.Id, permiso2.Id));
        await context.SaveChangesAsync();
        var repo = new RbacPermisoRepository(context);

        // Act
        await repo.UpdateRolPermisosAsync(rol.Id, new[] { permiso3.Id });

        // Assert
        var assigned = await repo.GetByRolIdAsync(rol.Id);
        assigned.Should().HaveCount(1);
        assigned.Should().Contain(p => p.Id == permiso3.Id);
    }

    [Fact]
    public async Task UpdateRolPermisosAsync_EmptyList_ClearsAllPermissions()
    {
        // Arrange
        using var context = CreateDbContext();
        var permiso1 = new Permiso(Guid.NewGuid(), "p1", null, "g1");
        var rol = new Rol(Guid.NewGuid(), "TestRol", null);
        context.CatalogoPermisos.Add(permiso1);
        context.Roles.Add(rol);
        context.RolesPermisos.Add(new RolPermiso(rol.Id, permiso1.Id));
        await context.SaveChangesAsync();
        var repo = new RbacPermisoRepository(context);

        // Act
        await repo.UpdateRolPermisosAsync(rol.Id, Enumerable.Empty<Guid>());

        // Assert
        var assigned = await repo.GetByRolIdAsync(rol.Id);
        assigned.Should().BeEmpty();
    }
}
