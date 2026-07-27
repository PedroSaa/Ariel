using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class RolPermisoTests
{
    [Fact]
    public void Constructor_WithValidData_SetsProperties()
    {
        // Arrange
        var rolId = Guid.NewGuid();
        var permisoId = Guid.NewGuid();

        // Act
        var rolPermiso = new RolPermiso(rolId, permisoId);

        // Assert
        rolPermiso.RolId.Should().Be(rolId);
        rolPermiso.PermisoId.Should().Be(permisoId);
    }

    [Fact]
    public void Constructor_WithEmptyRolId_ThrowsArgumentException()
    {
        // Act
        var act = () => new RolPermiso(Guid.Empty, Guid.NewGuid());

        // Assert
        act.Should().Throw<ArgumentException>()
           .WithMessage("*RolId*");
    }

    [Fact]
    public void Constructor_WithEmptyPermisoId_ThrowsArgumentException()
    {
        // Act
        var act = () => new RolPermiso(Guid.NewGuid(), Guid.Empty);

        // Assert
        act.Should().Throw<ArgumentException>()
           .WithMessage("*PermisoId*");
    }

    [Fact]
    public void NavigationProperties_AreNullByDefault()
    {
        // Act
        var rolPermiso = new RolPermiso(Guid.NewGuid(), Guid.NewGuid());

        // Assert
        rolPermiso.Rol.Should().BeNull();
        rolPermiso.Permiso.Should().BeNull();
    }
}
