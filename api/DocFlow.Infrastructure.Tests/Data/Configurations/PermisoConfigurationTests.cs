using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Data.Configurations;

public class PermisoConfigurationTests
{
    private static DbContextOptions<DocFlowDbContext> CreateInMemoryOptions()
    {
        return new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"PermisoConfigTest_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public void PermisoEntity_MappedToPermisosTable()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(Permiso));

        // Assert
        entityType.Should().NotBeNull();
        entityType!.GetTableName().Should().Be("permisos");
        entityType.GetSchema().Should().Be("docflow");
    }

    [Fact]
    public void PermisoEntity_HasIdAsPrimaryKey()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(Permiso));
        var key = entityType!.FindPrimaryKey();

        // Assert
        key.Should().NotBeNull();
        key!.Properties.Should().ContainSingle(p => p.Name == "Id");
    }

    [Fact]
    public void PermisoEntity_NombreProperty_HasMaxLengthAndIsRequired()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(Permiso));
        var nombreProp = entityType!.GetProperty("Nombre");

        // Assert
        nombreProp.GetMaxLength().Should().Be(100);
        nombreProp.IsNullable.Should().BeFalse();
        nombreProp.GetColumnName().Should().Be("nombre");
    }

    [Fact]
    public void PermisoEntity_NombreProperty_HasUniqueIndex()
    {
        // Arrange
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        // Act
        var entityType = context.Model.FindEntityType(typeof(Permiso));
        var nombreIndex = entityType!.GetIndexes()
            .FirstOrDefault(i => i.Properties.Any(p => p.Name == "Nombre"));

        // Assert
        nombreIndex.Should().NotBeNull();
        nombreIndex!.IsUnique.Should().BeTrue();
    }
}
