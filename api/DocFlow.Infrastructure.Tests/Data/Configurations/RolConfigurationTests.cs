using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Data.Configurations;

public class RolConfigurationTests
{
    private static DbContextOptions<DocFlowDbContext> CreateInMemoryOptions()
    {
        return new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"RolConfigTest_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public void RolEntity_HasManyRolPermisos()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(Rol));
        var navigation = entityType!.FindNavigation("RolPermisos");

        // Assert
        navigation.Should().NotBeNull();
        navigation!.IsCollection.Should().BeTrue();
        navigation.TargetEntityType.ClrType.Should().Be(typeof(RolPermiso));
        navigation.ForeignKey.PrincipalKey.Properties.Should().Contain(p => p.Name == "Id");
    }

    [Fact]
    public void RolEntity_RolPermisosNavigation_UsesRolIdForeignKey()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(Rol));
        var navigation = entityType!.FindNavigation("RolPermisos");

        // Assert
        var foreignKey = navigation!.ForeignKey;
        foreignKey.Properties.Should().ContainSingle(p => p.Name == "RolId");
        foreignKey.PrincipalEntityType.ClrType.Should().Be(typeof(Rol));
        foreignKey.PrincipalKey.Properties.Should().Contain(p => p.Name == "Id");
    }
}
