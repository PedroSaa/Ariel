using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class RolTests
{
    [Fact]
    public void Constructor_WithValidData_SetsProperties()
    {
        // Act
        var rol = new Rol(Guid.NewGuid(), "Administrador", "Rol con acceso total");

        // Assert
        rol.Nombre.Should().Be("Administrador");
        rol.Descripcion.Should().Be("Rol con acceso total");
    }

    [Fact]
    public void Constructor_WithoutDescripcion_SetsDescripcionToNull()
    {
        // Act
        var rol = new Rol(Guid.NewGuid(), "Usuario", null);

        // Assert
        rol.Descripcion.Should().BeNull();
    }

    [Fact]
    public void Constructor_SetsId()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var rol = new Rol(id, "Operador", "Operador del sistema");

        // Assert
        rol.Id.Should().Be(id);
    }

    [Fact]
    public void Update_WithValidData_UpdatesProperties()
    {
        // Arrange
        var rol = new Rol(Guid.NewGuid(), "Admin", "Original");

        // Act
        rol.Update("SuperAdmin", "Nueva descripción");

        // Assert
        rol.Nombre.Should().Be("SuperAdmin");
        rol.Descripcion.Should().Be("Nueva descripción");
    }

    [Fact]
    public void Update_WithNullDescripcion_SetsDescripcionToNull()
    {
        // Arrange
        var rol = new Rol(Guid.NewGuid(), "Admin", "Original");

        // Act
        rol.Update("NewName", null);

        // Assert
        rol.Nombre.Should().Be("NewName");
        rol.Descripcion.Should().BeNull();
    }

    [Fact]
    public void RolPermisos_NewRol_HasEmptyCollection()
    {
        // Arrange
        var rol = new Rol(Guid.NewGuid(), "Prueba", null);

        // Assert
        rol.RolPermisos.Should().NotBeNull();
        rol.RolPermisos.Should().BeEmpty();
    }

    [Fact]
    public void RolPermisos_CanAddRolPermiso()
    {
        // Arrange
        var rol = new Rol(Guid.NewGuid(), "Prueba", null);
        var rolPermiso = new RolPermiso(rol.Id, Guid.NewGuid());

        // Act
        rol.RolPermisos.Add(rolPermiso);

        // Assert
        rol.RolPermisos.Should().ContainSingle();
        rol.RolPermisos.Should().Contain(rolPermiso);
    }
}
