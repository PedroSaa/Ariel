using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class PermisoTests
{
    [Fact]
    public void Constructor_WithValidData_SetsAllProperties()
    {
        // Arrange
        var id = Guid.NewGuid();
        const string nombre = "bandeja.ver";
        const string descripcion = "Ver bandeja de documentos";
        const string grupo = "bandeja";

        // Act
        var permiso = new Permiso(id, nombre, descripcion, grupo);

        // Assert
        permiso.Id.Should().Be(id);
        permiso.Nombre.Should().Be(nombre);
        permiso.Descripcion.Should().Be(descripcion);
        permiso.Grupo.Should().Be(grupo);
        permiso.EsSistema.Should().BeFalse();
    }

    [Fact]
    public void Constructor_WithoutDescripcion_SetsDescripcionToNull()
    {
        // Act
        var permiso = new Permiso(Guid.NewGuid(), "documentos.crear", null, "documentos");

        // Assert
        permiso.Descripcion.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithEsSistemaTrue_SetsEsSistema()
    {
        // Act
        var permiso = new Permiso(Guid.NewGuid(), "admin.configuracion", null, "admin", esSistema: true);

        // Assert
        permiso.EsSistema.Should().BeTrue();
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsArgumentException()
    {
        // Act
        var act = () => new Permiso(Guid.Empty, "test", null, "test");

        // Assert
        act.Should().Throw<ArgumentException>()
           .WithMessage("*identificador*");
    }

    [Fact]
    public void Constructor_WithNullOrEmptyNombre_ThrowsArgumentException()
    {
        // Act
        var actNull = () => new Permiso(Guid.NewGuid(), null!, "desc", "grupo");
        var actEmpty = () => new Permiso(Guid.NewGuid(), "", "desc", "grupo");
        var actWhitespace = () => new Permiso(Guid.NewGuid(), "   ", "desc", "grupo");

        // Assert
        actNull.Should().Throw<ArgumentException>();
        actEmpty.Should().Throw<ArgumentException>();
        actWhitespace.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithNullOrEmptyGrupo_ThrowsArgumentException()
    {
        // Act
        var actNull = () => new Permiso(Guid.NewGuid(), "test", null, null!);
        var actEmpty = () => new Permiso(Guid.NewGuid(), "test", null, "");
        var actWhitespace = () => new Permiso(Guid.NewGuid(), "test", null, "   ");

        // Assert
        actNull.Should().Throw<ArgumentException>();
        actEmpty.Should().Throw<ArgumentException>();
        actWhitespace.Should().Throw<ArgumentException>();
    }
}
