using DocFlow.Application.RRHH.Queries.GetAsignacionJornada;
using DocFlow.Application.RRHH.Queries.GetAsignacionesJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Services;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Queries;

public class AsignacionJornadaQueryHandlerTests
{
    private static readonly Guid AJornadaId = Guid.NewGuid();
    private static readonly Guid ADestinoId = Guid.NewGuid();
    private static readonly Guid AUserId = Guid.NewGuid();

    private static AsignacionJornada CreateAsignacion(
        Guid? destinoId = null,
        NivelAsignacionJornada nivel = NivelAsignacionJornada.Trabajador,
        DateOnly? desde = null,
        DateOnly? hasta = null)
    {
        return AsignacionJornada.Crear(
            Guid.NewGuid(), AJornadaId, nivel,
            destinoId ?? ADestinoId,
            desde ?? new DateOnly(2026, 1, 1), hasta, AUserId);
    }

    // ─── GetAsignacionesJornada (list) ────────────────────────────────────────

    [Fact]
    public async Task GetAsignaciones_Should_Return_Paginated_Response()
    {
        var item = CreateAsignacion();
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetListAsync(It.IsAny<AsignacionJornadaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(([item], 1));

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new GetAsignacionesJornadaHandler(repo.Object, jornadaRepo.Object);
        var result = await handler.Handle(
            new GetAsignacionesJornadaQuery(Page: 1, PageSize: 20),
            CancellationToken.None);

        result.TotalItems.Should().Be(1);
        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAsignaciones_Should_Filter_By_DestinoId()
    {
        var item = CreateAsignacion(destinoId: ADestinoId);
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetListAsync(
                It.Is<AsignacionJornadaFilters>(f => f.DestinoId == ADestinoId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(([item], 1));

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new GetAsignacionesJornadaHandler(repo.Object, jornadaRepo.Object);
        var result = await handler.Handle(
            new GetAsignacionesJornadaQuery(DestinoId: ADestinoId, Page: 1, PageSize: 20),
            CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.Items[0].DestinoId.Should().Be(ADestinoId);
    }

    [Fact]
    public async Task GetAsignaciones_Should_Filter_SoloVigentes()
    {
        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetListAsync(
                It.Is<AsignacionJornadaFilters>(f => f.SoloVigentes == true),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(([], 0));

        var jornadaRepo = new Mock<IJornadaRepository>();

        var handler = new GetAsignacionesJornadaHandler(repo.Object, jornadaRepo.Object);
        var result = await handler.Handle(
            new GetAsignacionesJornadaQuery(SoloVigentes: true, Page: 1, PageSize: 20),
            CancellationToken.None);

        result.TotalItems.Should().Be(0);
    }

    // ─── Fix B: GetAsignacionesJornada list resolves JornadaNombre ───────────

    [Fact]
    public async Task GetAsignaciones_Should_Return_Items_With_JornadaNombre()
    {
        var jornadaId = Guid.NewGuid();
        var item = AsignacionJornada.Crear(
            Guid.NewGuid(), jornadaId, NivelAsignacionJornada.Trabajador,
            ADestinoId, new DateOnly(2026, 1, 1), null, AUserId);

        var jornada = Jornada.Crear(jornadaId, "Jornada Mañana", AUserId);

        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetListAsync(It.IsAny<AsignacionJornadaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(([item], 1));

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(jornadaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(jornada);

        var handler = new GetAsignacionesJornadaHandler(repo.Object, jornadaRepo.Object);
        var result = await handler.Handle(
            new GetAsignacionesJornadaQuery(Page: 1, PageSize: 20),
            CancellationToken.None);

        result.Items[0].JornadaNombre.Should().Be("Jornada Mañana");
    }

    [Fact]
    public async Task GetAsignaciones_Should_Use_Empty_JornadaNombre_When_Jornada_Not_Found()
    {
        var jornadaId = Guid.NewGuid();
        var item = AsignacionJornada.Crear(
            Guid.NewGuid(), jornadaId, NivelAsignacionJornada.Trabajador,
            ADestinoId, new DateOnly(2026, 1, 1), null, AUserId);

        var repo = new Mock<IAsignacionJornadaRepository>();
        repo.Setup(r => r.GetListAsync(It.IsAny<AsignacionJornadaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(([item], 1));

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new GetAsignacionesJornadaHandler(repo.Object, jornadaRepo.Object);
        var result = await handler.Handle(
            new GetAsignacionesJornadaQuery(Page: 1, PageSize: 20),
            CancellationToken.None);

        result.Items[0].JornadaNombre.Should().BeEmpty();
    }

    // ─── Fix C: SoloVigentes passes Chile-local date ──────────────────────────

    [Fact]
    public async Task GetAsignaciones_SoloVigentes_Passes_Chile_Local_Date_As_FechaReferencia()
    {
        var repo = new Mock<IAsignacionJornadaRepository>();
        AsignacionJornadaFilters? capturedFilters = null;
        repo.Setup(r => r.GetListAsync(It.IsAny<AsignacionJornadaFilters>(), It.IsAny<CancellationToken>()))
            .Callback<AsignacionJornadaFilters, CancellationToken>((f, _) => capturedFilters = f)
            .ReturnsAsync(([], 0));

        var jornadaRepo = new Mock<IJornadaRepository>();

        var handler = new GetAsignacionesJornadaHandler(repo.Object, jornadaRepo.Object);
        await handler.Handle(
            new GetAsignacionesJornadaQuery(SoloVigentes: true, Page: 1, PageSize: 20),
            CancellationToken.None);

        // The reference date must equal Chile local today, not UTC today
        var expectedChileToday = JornadaTimeZone.Today();
        capturedFilters!.FechaReferencia.Should().Be(expectedChileToday);
    }

    // ─── GetAsignacionJornada (single, Fix #1) ────────────────────────────────

    [Fact]
    public async Task GetAsignacionJornada_Found_Returns_Dto_With_JornadaNombre()
    {
        var asignacion = CreateAsignacion();
        var jornadaId = asignacion.JornadaId;
        var jornada = Jornada.Crear(jornadaId, "Jornada Estándar", AUserId);

        var repoAsig = new Mock<IAsignacionJornadaRepository>();
        repoAsig.Setup(r => r.GetByIdAsync(asignacion.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignacion);

        var repoJornada = new Mock<IJornadaRepository>();
        repoJornada.Setup(r => r.GetByIdAsync(jornadaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(jornada);

        var handler = new GetAsignacionJornadaHandler(repoAsig.Object, repoJornada.Object);
        var result = await handler.Handle(new GetAsignacionJornadaQuery(asignacion.Id), CancellationToken.None);

        result.Id.Should().Be(asignacion.Id);
        result.JornadaNombre.Should().Be("Jornada Estándar");
    }

    [Fact]
    public async Task GetAsignacionJornada_NotFound_Throws_KeyNotFoundException()
    {
        var id = Guid.NewGuid();

        var repoAsig = new Mock<IAsignacionJornadaRepository>();
        repoAsig.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AsignacionJornada?)null);

        var repoJornada = new Mock<IJornadaRepository>();

        var handler = new GetAsignacionJornadaHandler(repoAsig.Object, repoJornada.Object);

        var act = async () => await handler.Handle(new GetAsignacionJornadaQuery(id), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task GetAsignacionJornada_JornadaNotFound_Returns_EmptyNombre()
    {
        var asignacion = CreateAsignacion();

        var repoAsig = new Mock<IAsignacionJornadaRepository>();
        repoAsig.Setup(r => r.GetByIdAsync(asignacion.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignacion);

        var repoJornada = new Mock<IJornadaRepository>();
        repoJornada.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new GetAsignacionJornadaHandler(repoAsig.Object, repoJornada.Object);
        var result = await handler.Handle(new GetAsignacionJornadaQuery(asignacion.Id), CancellationToken.None);

        result.JornadaNombre.Should().BeEmpty();
    }
}
