using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class PrestamoTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues()
    {
        var archivadorId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        var prestamo = Prestamo.Crear(archivadorId, usuarioId);

        prestamo.ArchivadorId.Should().Be(archivadorId);
        prestamo.UsuarioId.Should().Be(usuarioId);
        prestamo.Estado.Should().Be(EstadoPrestamo.Activo);
        prestamo.FechaPrestamo.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        prestamo.FechaDevolucion.Should().BeNull();
        prestamo.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptOptionalObservation()
    {
        var prestamo = Prestamo.Crear(Guid.NewGuid(), Guid.NewGuid(), observacion: "Préstamo urgente");

        prestamo.Observacion.Should().Be("Préstamo urgente");
    }

    [Fact]
    public void Devolver_ShouldMarkAsDevuelto()
    {
        var prestamo = Prestamo.Crear(Guid.NewGuid(), Guid.NewGuid());

        prestamo.Devolver();

        prestamo.Estado.Should().Be(EstadoPrestamo.Devuelto);
        prestamo.FechaDevolucion.Should().NotBeNull();
        prestamo.FechaDevolucion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Devolver_ShouldThrow_WhenAlreadyDevuelto()
    {
        var prestamo = Prestamo.Crear(Guid.NewGuid(), Guid.NewGuid());
        prestamo.Devolver();

        var act = () => prestamo.Devolver();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("El préstamo ya fue devuelto o está vencido.");
    }

    [Fact]
    public void Devolver_ShouldThrow_WhenVencido()
    {
        var prestamo = Prestamo.Crear(Guid.NewGuid(), Guid.NewGuid());
        typeof(Prestamo).GetProperty("Estado")!
            .SetValue(prestamo, EstadoPrestamo.Vencido);

        var act = () => prestamo.Devolver();
        act.Should().Throw<InvalidOperationException>();
    }
}
