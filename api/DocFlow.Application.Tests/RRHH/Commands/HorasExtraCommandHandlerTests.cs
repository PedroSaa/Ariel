using DocFlow.Application.RRHH.Commands.AprobarHorasExtra;
using DocFlow.Application.RRHH.Commands.CancelarHorasExtra;
using DocFlow.Application.RRHH.Commands.CrearHorasExtra;
using DocFlow.Application.RRHH.Commands.EnviarHorasExtra;
using DocFlow.Application.RRHH.Commands.RechazarHorasExtra;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Commands;

public class HorasExtraCommandHandlerTests
{
    private static HorasExtra CreateHorasExtraPendiente()
    {
        var h = HorasExtra.Crear(
            Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(18, 0), new TimeOnly(21, 0),
            "Cierre mensual", Guid.NewGuid());
        h.Enviar(Guid.NewGuid());
        return h;
    }

    // ─── CrearHorasExtra ─────────────────────────────────────────────────────

    [Fact]
    public async Task Crear_Should_Persist_And_Return_Borrador()
    {
        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.AddAsync(It.IsAny<HorasExtra>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new CrearHorasExtraHandler(repo.Object);
        var cmd = new CrearHorasExtraCommand(
            Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(18, 0),
            new TimeOnly(21, 0),
            "Cierre mensual",
            Guid.NewGuid());

        var result = await handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Borrador");
        result.Id.Should().NotBeEmpty();
        repo.Verify(r => r.AddAsync(It.IsAny<HorasExtra>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Crear_Validator_Should_Require_Motivo()
    {
        var validator = new CrearHorasExtraValidator();
        validator.TestValidate(new CrearHorasExtraCommand(
                Guid.NewGuid(),
                new DateOnly(2026, 6, 1),
                new TimeOnly(18, 0),
                new TimeOnly(21, 0),
                "",
                Guid.NewGuid()))
            .ShouldHaveValidationErrorFor(x => x.Motivo);
    }

    [Fact]
    public void Crear_Validator_Should_Fail_When_HoraFin_Not_After_HoraInicio()
    {
        var validator = new CrearHorasExtraValidator();
        validator.TestValidate(new CrearHorasExtraCommand(
                Guid.NewGuid(),
                new DateOnly(2026, 6, 1),
                new TimeOnly(21, 0),
                new TimeOnly(18, 0),
                "Motivo",
                Guid.NewGuid()))
            .ShouldHaveValidationErrorFor(x => x.HoraFin);
    }

    // ─── EnviarHorasExtra ────────────────────────────────────────────────────

    [Fact]
    public async Task Enviar_Should_Move_To_Pendiente()
    {
        var horasExtra = HorasExtra.Crear(
            Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(18, 0), new TimeOnly(21, 0),
            "Cierre mensual", Guid.NewGuid());

        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(horasExtra.Id, It.IsAny<CancellationToken>())).ReturnsAsync(horasExtra);
        repo.Setup(r => r.SaveAsync(It.IsAny<HorasExtra>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new EnviarHorasExtraHandler(repo.Object);
        var result = await handler.Handle(new EnviarHorasExtraCommand(horasExtra.Id, Guid.NewGuid()), CancellationToken.None);

        result.Estado.Should().Be("Pendiente");
    }

    [Fact]
    public async Task Enviar_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((HorasExtra?)null);

        var handler = new EnviarHorasExtraHandler(repo.Object);
        var act = async () => await handler.Handle(new EnviarHorasExtraCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    // ─── AprobarHorasExtra ───────────────────────────────────────────────────

    [Fact]
    public async Task Aprobar_Should_Move_To_Aprobado()
    {
        var horasExtra = CreateHorasExtraPendiente();
        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(horasExtra.Id, It.IsAny<CancellationToken>())).ReturnsAsync(horasExtra);
        repo.Setup(r => r.SaveAsync(It.IsAny<HorasExtra>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new AprobarHorasExtraHandler(repo.Object);
        var result = await handler.Handle(new AprobarHorasExtraCommand(horasExtra.Id, Guid.NewGuid()), CancellationToken.None);

        result.Estado.Should().Be("Aprobado");
        result.AprobadoPor.Should().NotBeNull();
    }

    [Fact]
    public async Task Aprobar_Should_Throw_When_Not_Pendiente()
    {
        var horasExtra = HorasExtra.Crear(
            Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(18, 0), new TimeOnly(21, 0),
            "Cierre mensual", Guid.NewGuid());

        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(horasExtra.Id, It.IsAny<CancellationToken>())).ReturnsAsync(horasExtra);

        var handler = new AprobarHorasExtraHandler(repo.Object);
        var act = async () => await handler.Handle(new AprobarHorasExtraCommand(horasExtra.Id, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    // ─── RechazarHorasExtra ──────────────────────────────────────────────────

    [Fact]
    public async Task Rechazar_Should_Move_To_Rechazado()
    {
        var horasExtra = CreateHorasExtraPendiente();
        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(horasExtra.Id, It.IsAny<CancellationToken>())).ReturnsAsync(horasExtra);
        repo.Setup(r => r.SaveAsync(It.IsAny<HorasExtra>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new RechazarHorasExtraHandler(repo.Object);
        var result = await handler.Handle(new RechazarHorasExtraCommand(horasExtra.Id, Guid.NewGuid(), "No autorizado"), CancellationToken.None);

        result.Estado.Should().Be("Rechazado");
        result.MotivoRechazo.Should().Be("No autorizado");
    }

    [Fact]
    public void Rechazar_Validator_Should_Require_Motivo()
    {
        var validator = new RechazarHorasExtraValidator();
        validator.TestValidate(new RechazarHorasExtraCommand(Guid.NewGuid(), Guid.NewGuid(), ""))
            .ShouldHaveValidationErrorFor(x => x.MotivoRechazo);
    }

    // ─── CancelarHorasExtra ──────────────────────────────────────────────────

    [Fact]
    public async Task Cancelar_Should_Move_To_Cancelado_From_Borrador()
    {
        var horasExtra = HorasExtra.Crear(
            Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(18, 0), new TimeOnly(21, 0),
            "Cierre mensual", Guid.NewGuid());

        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(horasExtra.Id, It.IsAny<CancellationToken>())).ReturnsAsync(horasExtra);
        repo.Setup(r => r.SaveAsync(It.IsAny<HorasExtra>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new CancelarHorasExtraHandler(repo.Object);
        var result = await handler.Handle(new CancelarHorasExtraCommand(horasExtra.Id, Guid.NewGuid()), CancellationToken.None);

        result.Estado.Should().Be("Cancelado");
    }

    [Fact]
    public async Task Cancelar_Should_Throw_When_Aprobado()
    {
        var horasExtra = CreateHorasExtraPendiente();
        horasExtra.Aprobar(Guid.NewGuid());

        var repo = new Mock<IHorasExtraRepository>();
        repo.Setup(r => r.GetByIdAsync(horasExtra.Id, It.IsAny<CancellationToken>())).ReturnsAsync(horasExtra);

        var handler = new CancelarHorasExtraHandler(repo.Object);
        var act = async () => await handler.Handle(new CancelarHorasExtraCommand(horasExtra.Id, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
