using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Services;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;
using FluentAssertions;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Services;

/// <summary>
/// Unit tests for the pure calculation logic in CalculadoraCumplimientoJornada.
/// All inputs are already in local time (TimeOnly pairs) so no I/O or timezone
/// conversion happens inside these tests.
/// </summary>
public class CalculadoraCumplimientoJornadaTests
{
    // ── Helper: build a JornadaBloque ─────────────────────────────────────────

    private static JornadaBloque Bloque(
        TimeOnly inicio, TimeOnly fin, int colacion = 0,
        DiaSemana dia = DiaSemana.Lunes)
        => new(dia, inicio, fin, colacion);

    // ── Exact worked minutes (08:00–17:00, 60' colación) ─────────────────────

    [Fact]
    public void FullDay_Standard_Returns_480_MinutosTrabajados()
    {
        // 09:00 raw span = 540 min; minus 60 colacion = 480 expected
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0),  TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.MinutosTrabajados.Should().Be(540);   // raw paired minutes
        result.MinutosEsperados.Should().Be(480);    // bloque.MinutosLaborales
        result.AtrasoMinutos.Should().Be(0);
        result.SalidaAnticipadaMinutos.Should().Be(0);
        result.ConAtraso.Should().BeFalse();
        result.Estado.Should().Be(EstadoCumplimiento.Completa);
    }

    // ── Atraso > tolerancia ───────────────────────────────────────────────────

    [Fact]
    public void Atraso_15_Min_With_Tolerancia_10_Returns_ConAtraso_True()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 15), TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 10);

        result.AtrasoMinutos.Should().Be(15);
        result.ConAtraso.Should().BeTrue();
        result.Estado.Should().Be(EstadoCumplimiento.Completa);
    }

    // ── Atraso within tolerance ───────────────────────────────────────────────

    [Fact]
    public void Atraso_5_Min_With_Tolerancia_10_Returns_ConAtraso_False()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 5), TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 10);

        result.AtrasoMinutos.Should().Be(5);
        result.ConAtraso.Should().BeFalse();
    }

    // ── Salida anticipada ─────────────────────────────────────────────────────

    [Fact]
    public void SalidaAnticipada_30_Min_Is_Captured()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0),  TipoMarcaje.Entrada),
            (new TimeOnly(16, 30), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.SalidaAnticipadaMinutos.Should().Be(30);
    }

    // ── Odd marks → Incompleta ────────────────────────────────────────────────

    [Fact]
    public void OddMarks_Last_Entrada_Returns_Incompleta()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0), TipoMarcaje.Entrada),
            // missing salida
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.Incompleta);
    }

    // ── No marks → SinMarcas ─────────────────────────────────────────────────

    [Fact]
    public void NoMarks_Returns_SinMarcas()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>();

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.SinMarcas);
        result.MinutosTrabajados.Should().Be(0);
    }

    // ── No assignment → SinJornada ────────────────────────────────────────────

    [Fact]
    public void NullBloque_Returns_SinJornada()
    {
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0), TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque: null, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.SinJornada);
        result.MinutosEsperados.Should().Be(0);
    }

    // ── Multi-pair day (colación split: 08:00-13:00 + 14:00-17:00) ───────────

    [Fact]
    public void MultiPair_ColacionSplit_Sums_Both_Intervals()
    {
        // bloque: 08:00–17:00, 60' colacion → MinutosLaborales = 480
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0),  TipoMarcaje.Entrada),
            (new TimeOnly(13, 0), TipoMarcaje.Salida),
            (new TimeOnly(14, 0), TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        // pair 1: 08:00→13:00 = 300 min; pair 2: 14:00→17:00 = 180 min; total = 480
        result.MinutosTrabajados.Should().Be(480);
        result.Estado.Should().Be(EstadoCumplimiento.Completa);
        result.AtrasoMinutos.Should().Be(0);
        result.SalidaAnticipadaMinutos.Should().Be(0);
    }

    // ── Atraso = exact tolerance boundary (not late) ──────────────────────────

    [Fact]
    public void Atraso_Exactly_Tolerancia_Returns_ConAtraso_False()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 10), TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 10);

        result.AtrasoMinutos.Should().Be(10);
        result.ConAtraso.Should().BeFalse(); // exactly at tolerance → not late
    }

    // ── No bloque for day → SinJornada (even when assignment exists) ──────────

    [Fact]
    public void NullBloque_With_Marks_Still_Returns_SinJornada()
    {
        // This simulates: assignment exists but jornada has no bloque for this weekday.
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0), TipoMarcaje.Entrada),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque: null, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.SinJornada);
    }

    // ── Fix #6: Salida-only day must NOT be Completa ──────────────────────────

    [Fact]
    public void SalidaOnly_Returns_Incompleta()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 0);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(9, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.Incompleta);
    }

    [Fact]
    public void DoubleSalidaOnly_Returns_Incompleta()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 0);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(9, 0),  TipoMarcaje.Salida),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.Incompleta);
    }

    [Fact]
    public void EntradaOnly_Returns_Incompleta()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 0);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0), TipoMarcaje.Entrada),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.Incompleta);
    }

    [Fact]
    public void EntradaSalida_Returns_Completa()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 0);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0),  TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.Completa);
    }

    [Fact]
    public void TwoPairs_EntradaSalida_Returns_Completa()
    {
        var bloque = Bloque(new TimeOnly(8, 0), new TimeOnly(17, 0), colacion: 60);
        var marcajes = new List<(TimeOnly, TipoMarcaje)>
        {
            (new TimeOnly(8, 0),  TipoMarcaje.Entrada),
            (new TimeOnly(13, 0), TipoMarcaje.Salida),
            (new TimeOnly(14, 0), TipoMarcaje.Entrada),
            (new TimeOnly(17, 0), TipoMarcaje.Salida),
        };

        var result = CalculadoraCumplimientoJornada.Calcular(marcajes, bloque, toleranciaAtrasoMinutos: 0);

        result.Estado.Should().Be(EstadoCumplimiento.Completa);
    }
}
