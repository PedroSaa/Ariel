using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class RespaldoTests
{
    [Fact]
    public void Crear_Should_Set_Pendiente_Estado()
    {
        var respaldo = Respaldo.Crear(Guid.NewGuid(), "test", "/some/path");

        respaldo.Estado.Should().Be(EstadoRespaldo.Pendiente);
    }

    [Fact]
    public void MarcarEnProceso_Should_Set_Estado_To_EnProceso()
    {
        var respaldo = Respaldo.Crear(Guid.NewGuid(), "test", "/some/path");

        respaldo.MarcarEnProceso();

        respaldo.Estado.Should().Be(EstadoRespaldo.EnProceso);
    }

    [Fact]
    public void Completar_Should_Set_Estado_And_TamanioBytes_And_Ruta()
    {
        var respaldo = Respaldo.Crear(Guid.NewGuid(), "test", "/some/path");

        respaldo.Completar("/new/path/respaldo.sql.gz", 4096);

        respaldo.Estado.Should().Be(EstadoRespaldo.Completado);
        respaldo.TamanioBytes.Should().Be(4096);
        respaldo.Ruta.Should().Be("/new/path/respaldo.sql.gz");
    }

    [Fact]
    public void Fallar_Should_Set_Estado_To_Fallido()
    {
        var respaldo = Respaldo.Crear(Guid.NewGuid(), "test", "/some/path");

        respaldo.Fallar();

        respaldo.Estado.Should().Be(EstadoRespaldo.Fallido);
    }

    [Fact]
    public void Completar_Should_Not_Change_TamanioBytes_When_Zero()
    {
        var respaldo = Respaldo.Crear(Guid.NewGuid(), "test", "/some/path");

        respaldo.Completar("/path/file.sql.gz", 0);

        respaldo.TamanioBytes.Should().Be(0);
        respaldo.Estado.Should().Be(EstadoRespaldo.Completado);
    }
}
