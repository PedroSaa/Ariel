using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities.RRHH;

public class JornadaBloqueTests
{
    [Fact]
    public void Crear_Should_Succeed_With_Valid_Values()
    {
        var bloque = new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60);
        bloque.DiaSemana.Should().Be(DiaSemana.Lunes);
        bloque.HoraInicio.Should().Be(new TimeOnly(8, 0));
        bloque.HoraFin.Should().Be(new TimeOnly(17, 0));
        bloque.MinutosColacion.Should().Be(60);
    }

    [Fact]
    public void Crear_Should_Throw_When_HoraFin_LessThan_HoraInicio()
    {
        var act = () => new JornadaBloque(DiaSemana.Lunes, new TimeOnly(17, 0), new TimeOnly(8, 0), 0);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_HoraFin_EqualTo_HoraInicio()
    {
        var act = () => new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(8, 0), 0);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_MinutosColacion_Negative()
    {
        var act = () => new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), -1);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_MinutosColacion_Exceeds_Span()
    {
        // 08:00 -> 09:00 = 60 min span, 120 colacion would leave negative laborales
        var act = () => new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(9, 0), 120);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_MinutosColacion_EqualTo_Span()
    {
        // colacion equal to span leaves zero laborales — not a valid work block
        var act = () => new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(9, 0), 60);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void MinutosLaborales_Should_Return_Correct_Value()
    {
        // 8:00 -> 17:00 = 540 min total, 60 colacion => 480 min laborales
        var bloque = new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60);
        bloque.MinutosLaborales.Should().Be(480);
    }

    [Fact]
    public void MinutosLaborales_Zero_Colacion()
    {
        // 9:00 -> 13:00 = 240 min, 0 colacion
        var bloque = new JornadaBloque(DiaSemana.Sabado, new TimeOnly(9, 0), new TimeOnly(13, 0), 0);
        bloque.MinutosLaborales.Should().Be(240);
    }
}

public class JornadaTests
{
    private static Jornada CreateJornada(string nombre = "Jornada Estándar")
    {
        return Jornada.Crear(Guid.NewGuid(), nombre, Guid.NewGuid());
    }

    [Fact]
    public void Crear_Should_Return_Active_Jornada()
    {
        var jornada = CreateJornada();
        jornada.Activa.Should().BeTrue();
        jornada.Bloques.Should().BeEmpty();
        jornada.ToleranciaAtrasoMinutos.Should().Be(0);
    }

    [Fact]
    public void Crear_Should_Throw_When_Nombre_Empty()
    {
        var act = () => Jornada.Crear(Guid.NewGuid(), "", Guid.NewGuid());
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_Nombre_Whitespace()
    {
        var act = () => Jornada.Crear(Guid.NewGuid(), "   ", Guid.NewGuid());
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_Nombre_Exceeds_MaxLength()
    {
        var act = () => Jornada.Crear(Guid.NewGuid(), new string('A', 121), Guid.NewGuid());
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_CreadoPor_Empty()
    {
        var act = () => Jornada.Crear(Guid.NewGuid(), "Nombre", Guid.Empty);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Actualizar_Should_Update_Nombre_And_Descripcion()
    {
        var jornada = CreateJornada();
        jornada.Actualizar("Nueva Jornada", "Descripción", 10);
        jornada.Nombre.Should().Be("Nueva Jornada");
        jornada.Descripcion.Should().Be("Descripción");
        jornada.ToleranciaAtrasoMinutos.Should().Be(10);
    }

    [Fact]
    public void Actualizar_Should_Throw_When_Nombre_Empty()
    {
        var jornada = CreateJornada();
        var act = () => jornada.Actualizar("", null, 0);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Actualizar_Should_Throw_When_Tolerancia_Negative()
    {
        var jornada = CreateJornada();
        var act = () => jornada.Actualizar("Nombre", null, -5);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Desactivar_Should_Set_Activa_False()
    {
        var jornada = CreateJornada();
        jornada.Desactivar();
        jornada.Activa.Should().BeFalse();
    }

    [Fact]
    public void Activar_Should_Set_Activa_True()
    {
        var jornada = CreateJornada();
        jornada.Desactivar();
        jornada.Activar();
        jornada.Activa.Should().BeTrue();
    }

    [Fact]
    public void AgregarBloque_Should_Add_To_Bloques()
    {
        var jornada = CreateJornada();
        var bloque = new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60);
        jornada.AgregarBloque(bloque);
        jornada.Bloques.Should().HaveCount(1);
    }

    [Fact]
    public void AgregarBloque_Should_Throw_When_Same_DiaSemana_Added()
    {
        var jornada = CreateJornada();
        jornada.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(13, 0), 0));
        var act = () => jornada.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(14, 0), new TimeOnly(17, 0), 0));
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ReemplazarBloques_Should_Replace_All()
    {
        var jornada = CreateJornada();
        jornada.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));

        var nuevos = new List<JornadaBloque>
        {
            new(DiaSemana.Martes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60),
            new(DiaSemana.Miercoles, new TimeOnly(8, 0), new TimeOnly(17, 0), 60),
        };
        jornada.ReemplazarBloques(nuevos);

        jornada.Bloques.Should().HaveCount(2);
        jornada.Bloques.Should().Contain(b => b.DiaSemana == DiaSemana.Martes);
        jornada.Bloques.Should().NotContain(b => b.DiaSemana == DiaSemana.Lunes);
    }

    [Fact]
    public void ReemplazarBloques_Should_Throw_When_Duplicated_DiaSemana()
    {
        var jornada = CreateJornada();
        var duplicados = new List<JornadaBloque>
        {
            new(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(13, 0), 0),
            new(DiaSemana.Lunes, new TimeOnly(14, 0), new TimeOnly(17, 0), 0),
        };
        var act = () => jornada.ReemplazarBloques(duplicados);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void HorasSemanalesTeoricas_Should_Sum_All_Bloques()
    {
        var jornada = CreateJornada();
        // Lunes: 8:00-17:00, 60 colacion = 480 min
        // Martes: 8:00-17:00, 60 colacion = 480 min
        // Total = 960 min = 16 h
        jornada.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        jornada.AgregarBloque(new JornadaBloque(DiaSemana.Martes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));

        var horas = jornada.HorasSemanalesTeoricas();
        horas.Should().BeApproximately(16.0, 0.001);
    }

    [Fact]
    public void HorasSemanalesTeoricas_Should_Return_Zero_When_No_Bloques()
    {
        var jornada = CreateJornada();
        jornada.HorasSemanalesTeoricas().Should().Be(0);
    }
}
