using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class ArchivadorTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues()
    {
        var id = Guid.NewGuid();

        var archivador = Archivador.Crear(id, 2026, 5, "Caja-01");

        archivador.Id.Should().Be(id);
        archivador.Anio.Should().Be(2026);
        archivador.Mes.Should().Be(5);
        archivador.Caja.Should().Be("Caja-01");
        archivador.Estado.Should().Be(EstadoArchivador.Activo);
        archivador.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        archivador.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptOptionalDescription()
    {
        var archivador = Archivador.Crear(Guid.NewGuid(), 2026, 1, "Caja", descripcion: "Archivador de RRHH");

        archivador.Descripcion.Should().Be("Archivador de RRHH");
    }

    [Fact]
    public void Prestar_ShouldSetEstadoToEnPrestamo()
    {
        var archivador = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja");

        archivador.Prestar();

        archivador.Estado.Should().Be(EstadoArchivador.EnPrestamo);
        archivador.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Prestar_ShouldThrow_WhenNotActivo()
    {
        var archivador = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja");
        archivador.Prestar();

        var act = () => archivador.Prestar();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo se puede prestar un archivador en estado Activo.");
    }

    [Fact]
    public void Devolver_ShouldSetEstadoToActivo()
    {
        var archivador = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja");
        archivador.Prestar();

        archivador.Devolver();

        archivador.Estado.Should().Be(EstadoArchivador.Activo);
    }

    [Fact]
    public void Devolver_ShouldThrow_WhenNotEnPrestamo()
    {
        var archivador = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja");

        var act = () => archivador.Devolver();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo se puede devolver un archivador en estado EnPrestamo.");
    }

    [Fact]
    public void NavigationCollection_ShouldBeInitialized()
    {
        var archivador = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja");

        archivador.Prestamos.Should().NotBeNull();
    }
}
