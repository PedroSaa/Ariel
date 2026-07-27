using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class MarcajeTests
{
    [Fact]
    public void TipoMarcaje_ShouldContainOnlyEntradaAndSalida()
    {
        Enum.GetNames(typeof(TipoMarcaje)).Should().BeEquivalentTo("Entrada", "Salida");
    }

    [Fact]
    public void TipoMarcaje_ShouldKeepExpectedNumericValues()
    {
        ((int)TipoMarcaje.Entrada).Should().Be(0);
        ((int)TipoMarcaje.Salida).Should().Be(1);
    }

    [Fact]
    public void Registrar_ShouldCreateValidMarcaje()
    {
        var id = Guid.NewGuid();
        var empleadoId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();
        var registradoPor = Guid.NewGuid();
        var fechaHora = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
        var fechaLocal = new DateOnly(2026, 5, 14);

        var marcaje = Marcaje.Registrar(
            id,
            empleadoId,
            TipoMarcaje.Entrada,
            fechaHora,
            fechaLocal,
            departamentoId,
            registradoPor,
            "Edificio Consistorial");

        marcaje.Id.Should().Be(id);
        marcaje.EmpleadoId.Should().Be(empleadoId);
        marcaje.Tipo.Should().Be(TipoMarcaje.Entrada);
        marcaje.FechaHora.Should().Be(fechaHora);
        marcaje.FechaLocal.Should().Be(fechaLocal);
        marcaje.DepartamentoId.Should().Be(departamentoId);
        marcaje.Ubicacion.Should().Be("Edificio Consistorial");
        marcaje.CreadoEn.Should().Be(fechaHora);
        marcaje.RegistradoPor.Should().Be(registradoPor);
    }

    [Fact]
    public void Registrar_ShouldRejectEmptyEmpleadoId()
    {
        var act = () => Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.Empty,
            TipoMarcaje.Entrada,
            UtcNow(),
            FechaLocalValida(),
            Guid.NewGuid(),
            Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithParameterName("empleadoId");
    }

    [Fact]
    public void Registrar_ShouldRejectEmptyDepartamentoId()
    {
        var act = () => Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoMarcaje.Entrada,
            UtcNow(),
            FechaLocalValida(),
            Guid.Empty,
            Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithParameterName("departamentoId");
    }

    [Fact]
    public void Registrar_ShouldRejectEmptyRegistradoPor()
    {
        var act = () => Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoMarcaje.Entrada,
            UtcNow(),
            FechaLocalValida(),
            Guid.NewGuid(),
            Guid.Empty);

        act.Should().Throw<ArgumentException>().WithParameterName("registradoPor");
    }

    [Fact]
    public void Registrar_ShouldRejectDefaultFechaHora()
    {
        var act = () => Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoMarcaje.Entrada,
            default,
            FechaLocalValida(),
            Guid.NewGuid(),
            Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithParameterName("fechaHora");
    }

    [Fact]
    public void Registrar_ShouldRejectNonUtcFechaHora()
    {
        var localDateTime = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);

        var act = () => Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoMarcaje.Entrada,
            localDateTime,
            FechaLocalValida(),
            Guid.NewGuid(),
            Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithParameterName("fechaHora");
    }

    [Fact]
    public void Registrar_ShouldRejectDefaultFechaLocal()
    {
        var act = () => Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoMarcaje.Entrada,
            UtcNow(),
            default,
            Guid.NewGuid(),
            Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithParameterName("fechaLocal");
    }

    [Fact]
    public void Registrar_ShouldAllowNullUbicacion()
    {
        var marcaje = Marcaje.Registrar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoMarcaje.Salida,
            UtcNow(),
            FechaLocalValida(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            null);

        marcaje.Ubicacion.Should().BeNull();
    }

    [Fact]
    public void Marcaje_ShouldNotExposeHoursOrTotalsLogic()
    {
        typeof(Marcaje)
            .GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName)
            .Select(method => method.Name)
            .Should()
            .BeEquivalentTo("Registrar");

        typeof(Marcaje)
            .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly)
            .Select(property => property.Name)
            .Should()
            .NotContain(name => name.Contains("Hora", StringComparison.OrdinalIgnoreCase) && !string.Equals(name, nameof(Marcaje.FechaHora), StringComparison.Ordinal))
            .And.NotContain(name => name.Contains("Total", StringComparison.OrdinalIgnoreCase));
    }

    private static DateOnly FechaLocalValida() => new(2026, 5, 14);

    private static DateTime UtcNow() => DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
}
