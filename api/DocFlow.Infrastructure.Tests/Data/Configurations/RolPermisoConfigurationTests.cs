using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Data.Configurations;

public class RolPermisoConfigurationTests
{
    private static DbContextOptions<DocFlowDbContext> CreateInMemoryOptions()
    {
        return new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"RolPermisoConfigTest_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public void RolPermisoEntity_MappedToRolesPermisosTable()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(RolPermiso));

        // Assert
        entityType.Should().NotBeNull();
        entityType!.GetTableName().Should().Be("roles_permisos");
        entityType.GetSchema().Should().Be("docflow");
    }

    [Fact]
    public void RolPermisoEntity_HasCompositePrimaryKey()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(RolPermiso));
        var key = entityType!.FindPrimaryKey();

        // Assert
        key.Should().NotBeNull();
        key!.Properties.Should().HaveCount(2);
        key.Properties.Should().Contain(p => p.Name == "RolId");
        key.Properties.Should().Contain(p => p.Name == "PermisoId");
    }

    [Fact]
    public void RolPermisoEntity_HasForeignKeyToRol()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(RolPermiso));
        var foreignKeys = entityType!.GetForeignKeys();

        // Assert
        foreignKeys.Should().Contain(fk =>
            fk.PrincipalEntityType.ClrType == typeof(Rol) &&
            fk.Properties.Any(p => p.Name == "RolId"));
    }

    [Fact]
    public void RolPermisoEntity_HasForeignKeyToPermiso()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(RolPermiso));
        var foreignKeys = entityType!.GetForeignKeys();

        // Assert
        foreignKeys.Should().Contain(fk =>
            fk.PrincipalEntityType.ClrType == typeof(Permiso) &&
            fk.Properties.Any(p => p.Name == "PermisoId"));
    }
}
