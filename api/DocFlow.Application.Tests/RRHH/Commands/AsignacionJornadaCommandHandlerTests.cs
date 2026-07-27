using DocFlow.Application.RRHH.Commands.AsignarJornada;
using DocFlow.Application.RRHH.Commands.EliminarAsignacionJornada;
using DocFlow.Application.RRHH.Commands.FinalizarAsignacionJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Commands;

public class AsignarJornadaCommandHandlerTests
{
    private static readonly Guid AJornadaId = Guid.NewGuid();
    private static readonly Guid ADestinoId = Guid.NewGuid();
    private static readonly Guid AUserId = Guid.NewGuid();

    private static AsignacionJornada CreateAsignacion(
        DateOnly? desde = null,
        DateOnly? hasta = null,
        NivelAsignacionJornada nivel = NivelAsignacionJornada.Trabajador)
    {
        return AsignacionJornada.Crear(
            Guid.NewGuid(), AJornadaId, nivel, ADestinoId,
            desde ?? new DateOnly(2026, 1, 1), hasta, AUserId);
    }

    // ─── AsignarJornada — happy path ──────────────────────────────────────────

    [Fact]
    public async Task AsignarJornada_Should_Persist_And_Return_Dto()
    {
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetSolapadasAsync(
                It.IsAny<NivelAsignacionJornada>(), It.IsAny<Guid>(),
                It.IsAny<DateOnly>(), It.IsAny<DateOnly?>(), It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        repo.Setup(r => r.AddAsync(It.IsAny<AsignacionJornada>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new AsignarJornadaHandler(repo.Object);
        var cmd = new AsignarJornadaCommand(
            AJornadaId, NivelAsignacionJornada.Trabajador, ADestinoId,
            new DateOnly(2026, 1, 1), null, AUserId);

        var result = await handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.JornadaId.Should().Be(AJornadaId);
        result.Nivel.Should().Be(NivelAsignacionJornada.Trabajador.ToString());
        repo.Verify(r => r.AddAsync(It.IsAny<AsignacionJornada>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ─── AsignarJornada — overlap rejection ───────────────────────────────────

    [Fact]
    public async Task AsignarJornada_Should_Throw_ValidationException_When_Overlap_Exists()
    {
        var existing = CreateAsignacion();
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetSolapadasAsync(
                It.IsAny<NivelAsignacionJornada>(), It.IsAny<Guid>(),
                It.IsAny<DateOnly>(), It.IsAny<DateOnly?>(), It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([existing]);

        var handler = new AsignarJornadaHandler(repo.Object);
        var cmd = new AsignarJornadaCommand(
            AJornadaId, NivelAsignacionJornada.Trabajador, ADestinoId,
            new DateOnly(2026, 6, 1), null, AUserId);

        var act = async () => await handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("*solapamiento*");
    }

    // ─── AsignarJornada — validator ───────────────────────────────────────────

    [Fact]
    public void AsignarJornada_Validator_Should_Require_JornadaId()
    {
        var validator = new AsignarJornadaValidator();
        validator.TestValidate(new AsignarJornadaCommand(
            Guid.Empty, NivelAsignacionJornada.Trabajador, ADestinoId,
            new DateOnly(2026, 1, 1), null, AUserId))
            .ShouldHaveValidationErrorFor(x => x.JornadaId);
    }

    [Fact]
    public void AsignarJornada_Validator_Should_Require_DestinoId()
    {
        var validator = new AsignarJornadaValidator();
        validator.TestValidate(new AsignarJornadaCommand(
            AJornadaId, NivelAsignacionJornada.Trabajador, Guid.Empty,
            new DateOnly(2026, 1, 1), null, AUserId))
            .ShouldHaveValidationErrorFor(x => x.DestinoId);
    }

    [Fact]
    public void AsignarJornada_Validator_Should_Reject_FechaHasta_Before_FechaDesde()
    {
        var validator = new AsignarJornadaValidator();
        var result = validator.TestValidate(new AsignarJornadaCommand(
            AJornadaId, NivelAsignacionJornada.Trabajador, ADestinoId,
            new DateOnly(2026, 6, 1), new DateOnly(2026, 5, 31), AUserId));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AsignarJornada_Validator_Should_Accept_Null_FechaHasta()
    {
        var validator = new AsignarJornadaValidator();
        var result = validator.TestValidate(new AsignarJornadaCommand(
            AJornadaId, NivelAsignacionJornada.Trabajador, ADestinoId,
            new DateOnly(2026, 1, 1), null, AUserId));
        result.IsValid.Should().BeTrue();
    }

    // ─── FinalizarAsignacionJornada ───────────────────────────────────────────

    [Fact]
    public async Task FinalizarAsignacion_Should_Set_FechaHasta()
    {
        var asignacion = CreateAsignacion(desde: new DateOnly(2026, 1, 1));
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(asignacion.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignacion);
        repo.Setup(r => r.SaveAsync(It.IsAny<AsignacionJornada>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new FinalizarAsignacionJornadaHandler(repo.Object);
        var hasta = new DateOnly(2026, 6, 30);
        var result = await handler.Handle(
            new FinalizarAsignacionJornadaCommand(asignacion.Id, hasta),
            CancellationToken.None);

        result.FechaHasta.Should().Be(hasta.ToString("yyyy-MM-dd"));
    }

    [Fact]
    public async Task FinalizarAsignacion_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AsignacionJornada?)null);

        var handler = new FinalizarAsignacionJornadaHandler(repo.Object);
        var act = async () => await handler.Handle(
            new FinalizarAsignacionJornadaCommand(Guid.NewGuid(), new DateOnly(2026, 6, 30)),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    // ─── EliminarAsignacionJornada ────────────────────────────────────────────

    [Fact]
    public async Task EliminarAsignacion_Should_Delete()
    {
        var asignacion = CreateAsignacion();
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(asignacion.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignacion);
        repo.Setup(r => r.DeleteAsync(asignacion, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new EliminarAsignacionJornadaHandler(repo.Object);
        await handler.Handle(
            new EliminarAsignacionJornadaCommand(asignacion.Id),
            CancellationToken.None);

        repo.Verify(r => r.DeleteAsync(asignacion, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EliminarAsignacion_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AsignacionJornada?)null);

        var handler = new EliminarAsignacionJornadaHandler(repo.Object);
        var act = async () => await handler.Handle(
            new EliminarAsignacionJornadaCommand(Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
