using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class EmailPollingLogTests
{
    [Fact]
    public void Iniciar_ShouldSetCuentaAndStartedAt()
    {
        var id = Guid.NewGuid();
        var cuentaId = Guid.NewGuid();

        var log = EmailPollingLog.Iniciar(id, cuentaId);

        log.Id.Should().Be(id);
        log.CuentaId.Should().Be(cuentaId);
        log.IniciadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        log.FinalizadoEn.Should().BeNull();
    }

    [Fact]
    public void Completar_ShouldSetCountsAndFinishedAt()
    {
        var log = EmailPollingLog.Iniciar(Guid.NewGuid(), Guid.NewGuid());

        log.Completar(recibidos: 3, procesados: 2, errores: 1, errorMensaje: "Uno falló.");

        log.Recibidos.Should().Be(3);
        log.Procesados.Should().Be(2);
        log.Errores.Should().Be(1);
        log.ErrorMensaje.Should().Be("Uno falló.");
        log.FinalizadoEn.Should().NotBeNull();
    }

    [Fact]
    public void Completar_ShouldRejectSecondCompletion()
    {
        var log = EmailPollingLog.Iniciar(Guid.NewGuid(), Guid.NewGuid());
        log.Completar(recibidos: 1, procesados: 1, errores: 0);

        var act = () => log.Completar(recibidos: 1, procesados: 1, errores: 0);

        act.Should().Throw<InvalidOperationException>();
    }
}
