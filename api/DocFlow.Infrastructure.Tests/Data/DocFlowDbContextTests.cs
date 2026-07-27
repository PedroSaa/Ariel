using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Data;

public class DocFlowDbContextTests
{
    private static DbContextOptions<DocFlowDbContext> CreateInMemoryOptions()
    {
        return new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"DbContextTest_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public void DbContext_HasPermisosRbacDbSet()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var permisos = context.Set<Permiso>();

        // Assert
        permisos.Should().NotBeNull();
        permisos.EntityType.ClrType.Should().Be(typeof(Permiso));
    }

    [Fact]
    public void DbContext_HasRolesPermisosDbSet()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var rolesPermisos = context.Set<RolPermiso>();

        // Assert
        rolesPermisos.Should().NotBeNull();
        rolesPermisos.EntityType.ClrType.Should().Be(typeof(RolPermiso));
    }

    [Fact]
    public void DbContext_CanAddAndQueryRbacEntities()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());
        var permiso = new Permiso(Guid.NewGuid(), "test.permiso", "Test", "test");
        var rol = new Rol(Guid.NewGuid(), "TestRol", null);
        var rolPermiso = new RolPermiso(rol.Id, permiso.Id);

        // Act
        context.Set<Permiso>().Add(permiso);
        context.Set<Rol>().Add(rol);
        context.Set<RolPermiso>().Add(rolPermiso);
        context.SaveChanges();

        // Assert
        var savedPermisos = context.Set<Permiso>().ToList();
        savedPermisos.Should().ContainSingle(p => p.Id == permiso.Id);

        var savedRolesPermisos = context.Set<RolPermiso>().ToList();
        savedRolesPermisos.Should().ContainSingle(rp => rp.RolId == rol.Id && rp.PermisoId == permiso.Id);
    }
}
