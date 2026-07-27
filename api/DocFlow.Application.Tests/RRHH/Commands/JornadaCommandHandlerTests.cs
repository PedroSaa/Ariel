using DocFlow.Application.RRHH.Commands.ActualizarJornada;
using DocFlow.Application.RRHH.Commands.CambiarEstadoJornada;
using DocFlow.Application.RRHH.Commands.CrearJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Commands;

public class JornadaCommandHandlerTests
{
    private static Jornada CreateJornada(string nombre = "Jornada Test")
        => Jornada.Crear(Guid.NewGuid(), nombre, Guid.NewGuid());

    // ─── CrearJornada ─────────────────────────────────────────────────────────

    [Fact]
    public async Task CrearJornada_Should_Persist_And_Return_Dto()
    {
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.AddAsync(It.IsAny<Jornada>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new CrearJornadaHandler(repo.Object);
        var cmd = new CrearJornadaCommand("Jornada Estándar", null, 5, Guid.NewGuid());

        var result = await handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.Nombre.Should().Be("Jornada Estándar");
        result.Activa.Should().BeTrue();
        repo.Verify(r => r.AddAsync(It.IsAny<Jornada>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void CrearJornada_Validator_Should_Require_Nombre()
    {
        var validator = new CrearJornadaValidator();
        validator.TestValidate(new CrearJornadaCommand("", null, 0, Guid.NewGuid()))
            .ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void CrearJornada_Validator_Should_Reject_Negative_Tolerancia()
    {
        var validator = new CrearJornadaValidator();
        validator.TestValidate(new CrearJornadaCommand("Nombre", null, -1, Guid.NewGuid()))
            .ShouldHaveValidationErrorFor(x => x.ToleranciaAtrasoMinutos);
    }

    [Fact]
    public void CrearJornada_Validator_Should_Require_CreadoPor()
    {
        var validator = new CrearJornadaValidator();
        validator.TestValidate(new CrearJornadaCommand("Nombre", null, 0, Guid.Empty))
            .ShouldHaveValidationErrorFor(x => x.CreadoPor);
    }

    // ─── ActualizarJornada ────────────────────────────────────────────────────

    [Fact]
    public async Task ActualizarJornada_Should_Update_And_Return_Dto()
    {
        var jornada = CreateJornada();
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(jornada.Id, It.IsAny<CancellationToken>())).ReturnsAsync(jornada);
        repo.Setup(r => r.SaveAsync(It.IsAny<Jornada>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new ActualizarJornadaHandler(repo.Object);
        var cmd = new ActualizarJornadaCommand(jornada.Id, "Nombre Actualizado", "Nueva desc", 15, []);

        var result = await handler.Handle(cmd, CancellationToken.None);

        result.Nombre.Should().Be("Nombre Actualizado");
        result.ToleranciaAtrasoMinutos.Should().Be(15);
    }

    [Fact]
    public async Task ActualizarJornada_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new ActualizarJornadaHandler(repo.Object);
        var act = async () => await handler.Handle(
            new ActualizarJornadaCommand(Guid.NewGuid(), "Nombre", null, 0, []),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public void ActualizarJornada_Validator_Should_Require_Nombre()
    {
        var validator = new ActualizarJornadaValidator();
        validator.TestValidate(new ActualizarJornadaCommand(Guid.NewGuid(), "", null, 0, []))
            .ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void ActualizarJornada_Validator_Should_Reject_Bloque_HoraFin_Before_HoraInicio()
    {
        var validator = new ActualizarJornadaValidator();
        var bloques = new List<BloqueRequest>
        {
            new(DiaSemana.Lunes, new TimeOnly(17, 0), new TimeOnly(8, 0), 0),
        };
        var result = validator.TestValidate(
            new ActualizarJornadaCommand(Guid.NewGuid(), "Nombre", null, 0, bloques));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ActualizarJornada_Validator_Should_Reject_Bloque_Colacion_Exceeding_Span()
    {
        var validator = new ActualizarJornadaValidator();
        var bloques = new List<BloqueRequest>
        {
            new(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(9, 0), 120),
        };
        var result = validator.TestValidate(
            new ActualizarJornadaCommand(Guid.NewGuid(), "Nombre", null, 0, bloques));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ActualizarJornada_Validator_Should_Reject_Duplicate_DiaSemana()
    {
        var validator = new ActualizarJornadaValidator();
        var bloques = new List<BloqueRequest>
        {
            new(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(13, 0), 0),
            new(DiaSemana.Lunes, new TimeOnly(14, 0), new TimeOnly(17, 0), 0),
        };
        var result = validator.TestValidate(
            new ActualizarJornadaCommand(Guid.NewGuid(), "Nombre", null, 0, bloques));
        result.ShouldHaveValidationErrorFor(x => x.Bloques);
    }

    [Fact]
    public void ActualizarJornada_Validator_Should_Accept_Valid_Bloques()
    {
        var validator = new ActualizarJornadaValidator();
        var bloques = new List<BloqueRequest>
        {
            new(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60),
            new(DiaSemana.Martes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60),
        };
        var result = validator.TestValidate(
            new ActualizarJornadaCommand(Guid.NewGuid(), "Nombre", null, 0, bloques));
        result.IsValid.Should().BeTrue();
    }

    // ─── CambiarEstadoJornada ─────────────────────────────────────────────────

    [Fact]
    public async Task CambiarEstadoJornada_Activar_Should_Return_Active()
    {
        var jornada = CreateJornada();
        jornada.Desactivar();

        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(jornada.Id, It.IsAny<CancellationToken>())).ReturnsAsync(jornada);
        repo.Setup(r => r.SaveAsync(It.IsAny<Jornada>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new CambiarEstadoJornadaHandler(repo.Object);
        var result = await handler.Handle(new CambiarEstadoJornadaCommand(jornada.Id, true), CancellationToken.None);

        result.Activa.Should().BeTrue();
    }

    [Fact]
    public async Task CambiarEstadoJornada_Desactivar_Should_Return_Inactive()
    {
        var jornada = CreateJornada();
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(jornada.Id, It.IsAny<CancellationToken>())).ReturnsAsync(jornada);
        repo.Setup(r => r.SaveAsync(It.IsAny<Jornada>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new CambiarEstadoJornadaHandler(repo.Object);
        var result = await handler.Handle(new CambiarEstadoJornadaCommand(jornada.Id, false), CancellationToken.None);

        result.Activa.Should().BeFalse();
    }

    [Fact]
    public async Task CambiarEstadoJornada_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new CambiarEstadoJornadaHandler(repo.Object);
        var act = async () => await handler.Handle(
            new CambiarEstadoJornadaCommand(Guid.NewGuid(), true),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
