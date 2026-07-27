using DocFlow.Application.RRHH.Commands.AprobarPermiso;
using DocFlow.Application.RRHH.Commands.CancelarPermiso;
using DocFlow.Application.RRHH.Commands.CrearPermiso;
using DocFlow.Application.RRHH.Commands.EnviarPermiso;
using DocFlow.Application.RRHH.Commands.RechazarPermiso;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Commands;

public class PermisoCommandHandlerTests
{
    private static Permiso CreatePermisoPendiente()
    {
        var p = Permiso.Crear(
            Guid.NewGuid(), Guid.NewGuid(), TipoPermiso.Administrativo,
            "Trámite personal", new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 2), Guid.NewGuid());
        p.Enviar(Guid.NewGuid());
        return p;
    }

    // ─── CrearPermiso ────────────────────────────────────────────────────────

    [Fact]
    public async Task Crear_Should_Persist_And_Return_Borrador()
    {
        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.AddAsync(It.IsAny<Permiso>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new CrearPermisoHandler(repo.Object);
        var cmd = new CrearPermisoCommand(
            Guid.NewGuid(), TipoPermiso.Personal, "Médico",
            new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 1), Guid.NewGuid());

        var result = await handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Borrador");
        result.Id.Should().NotBeEmpty();
        repo.Verify(r => r.AddAsync(It.IsAny<Permiso>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Crear_Validator_Should_Require_Motivo()
    {
        var validator = new CrearPermisoValidator();
        validator.TestValidate(new CrearPermisoCommand(
                Guid.NewGuid(), TipoPermiso.Personal, "",
                new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 1), Guid.NewGuid()))
            .ShouldHaveValidationErrorFor(x => x.Motivo);
    }

    [Fact]
    public void Crear_Validator_Should_Fail_When_FechaFin_Before_FechaInicio()
    {
        var validator = new CrearPermisoValidator();
        validator.TestValidate(new CrearPermisoCommand(
                Guid.NewGuid(), TipoPermiso.Personal, "Motivo",
                new DateOnly(2026, 6, 5), new DateOnly(2026, 6, 1), Guid.NewGuid()))
            .ShouldHaveValidationErrorFor(x => x.FechaFin);
    }

    [Fact]
    public void Crear_Validator_Should_Require_Horas_When_Parcial()
    {
        var validator = new CrearPermisoValidator();
        var result = validator.TestValidate(new CrearPermisoCommand(
            Guid.NewGuid(), TipoPermiso.Personal, "Médico",
            new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 1), Guid.NewGuid(),
            EsJornadaCompleta: false));

        result.ShouldHaveValidationErrorFor(x => x.HoraInicio);
        result.ShouldHaveValidationErrorFor(x => x.HoraFin);
    }

    // ─── EnviarPermiso ───────────────────────────────────────────────────────

    [Fact]
    public async Task Enviar_Should_Move_To_Pendiente()
    {
        var permiso = Permiso.Crear(
            Guid.NewGuid(), Guid.NewGuid(), TipoPermiso.Administrativo,
            "Trámite", new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 2), Guid.NewGuid());

        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(permiso.Id, It.IsAny<CancellationToken>())).ReturnsAsync(permiso);
        repo.Setup(r => r.SaveAsync(It.IsAny<Permiso>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new EnviarPermisoHandler(repo.Object);
        var result = await handler.Handle(new EnviarPermisoCommand(permiso.Id, Guid.NewGuid()), CancellationToken.None);

        result.Estado.Should().Be("Pendiente");
    }

    [Fact]
    public async Task Enviar_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Permiso?)null);

        var handler = new EnviarPermisoHandler(repo.Object);
        var act = async () => await handler.Handle(new EnviarPermisoCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    // ─── AprobarPermiso ──────────────────────────────────────────────────────

    [Fact]
    public async Task Aprobar_Should_Move_To_Aprobado()
    {
        var permiso = CreatePermisoPendiente();
        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(permiso.Id, It.IsAny<CancellationToken>())).ReturnsAsync(permiso);
        repo.Setup(r => r.SaveAsync(It.IsAny<Permiso>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new AprobarPermisoHandler(repo.Object);
        var result = await handler.Handle(new AprobarPermisoCommand(permiso.Id, Guid.NewGuid()), CancellationToken.None);

        result.Estado.Should().Be("Aprobado");
        result.AprobadoPor.Should().NotBeNull();
    }

    [Fact]
    public async Task Aprobar_Should_Throw_When_Not_Pendiente()
    {
        var permiso = Permiso.Crear(
            Guid.NewGuid(), Guid.NewGuid(), TipoPermiso.Administrativo,
            "Trámite", new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 2), Guid.NewGuid());

        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(permiso.Id, It.IsAny<CancellationToken>())).ReturnsAsync(permiso);

        var handler = new AprobarPermisoHandler(repo.Object);
        var act = async () => await handler.Handle(new AprobarPermisoCommand(permiso.Id, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    // ─── RechazarPermiso ─────────────────────────────────────────────────────

    [Fact]
    public async Task Rechazar_Should_Move_To_Rechazado()
    {
        var permiso = CreatePermisoPendiente();
        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(permiso.Id, It.IsAny<CancellationToken>())).ReturnsAsync(permiso);
        repo.Setup(r => r.SaveAsync(It.IsAny<Permiso>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new RechazarPermisoHandler(repo.Object);
        var result = await handler.Handle(new RechazarPermisoCommand(permiso.Id, Guid.NewGuid(), "Sin presupuesto"), CancellationToken.None);

        result.Estado.Should().Be("Rechazado");
        result.MotivoRechazo.Should().Be("Sin presupuesto");
    }

    [Fact]
    public void Rechazar_Validator_Should_Require_Motivo()
    {
        var validator = new RechazarPermisoValidator();
        validator.TestValidate(new RechazarPermisoCommand(Guid.NewGuid(), Guid.NewGuid(), ""))
            .ShouldHaveValidationErrorFor(x => x.MotivoRechazo);
    }

    // ─── CancelarPermiso ─────────────────────────────────────────────────────

    [Fact]
    public async Task Cancelar_Should_Move_To_Cancelado_From_Borrador()
    {
        var permiso = Permiso.Crear(
            Guid.NewGuid(), Guid.NewGuid(), TipoPermiso.Administrativo,
            "Trámite", new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 2), Guid.NewGuid());

        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(permiso.Id, It.IsAny<CancellationToken>())).ReturnsAsync(permiso);
        repo.Setup(r => r.SaveAsync(It.IsAny<Permiso>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new CancelarPermisoHandler(repo.Object);
        var result = await handler.Handle(new CancelarPermisoCommand(permiso.Id, Guid.NewGuid()), CancellationToken.None);

        result.Estado.Should().Be("Cancelado");
    }

    [Fact]
    public async Task Cancelar_Should_Throw_When_Aprobado()
    {
        var permiso = CreatePermisoPendiente();
        permiso.Aprobar(Guid.NewGuid());

        var repo = new Mock<IPermisoRepository>();
        repo.Setup(r => r.GetByIdAsync(permiso.Id, It.IsAny<CancellationToken>())).ReturnsAsync(permiso);

        var handler = new CancelarPermisoHandler(repo.Object);
        var act = async () => await handler.Handle(new CancelarPermisoCommand(permiso.Id, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
