using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetResumenJornadaDiaria;
using DocFlow.Application.RRHH.Queries.GetResumenEquipoJornada;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Queries;

public class GetResumenJornadaDiariaHandlerTests
{
    private static readonly Guid EmpleadoId = Guid.NewGuid();
    private static readonly Guid DeptId = Guid.NewGuid();
    private static readonly Guid JornadaId = Guid.NewGuid();
    private static readonly Guid UserId = Guid.NewGuid();

    private static SeUsuari CreateEmpleado()
        => SeUsuari.Crear(EmpleadoId, "EMP001", "hash", departamentoId: DeptId);

    private static Jornada CreateJornada()
    {
        var j = Jornada.Crear(JornadaId, "Jornada Estándar", UserId, toleranciaAtrasoMinutos: 10);
        j.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        j.AgregarBloque(new JornadaBloque(DiaSemana.Martes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        j.AgregarBloque(new JornadaBloque(DiaSemana.Miercoles, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        j.AgregarBloque(new JornadaBloque(DiaSemana.Jueves, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        j.AgregarBloque(new JornadaBloque(DiaSemana.Viernes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        return j;
    }

    private static AsignacionJornada CreateAsignacion()
        => AsignacionJornada.Crear(
            Guid.NewGuid(), JornadaId, NivelAsignacionJornada.Trabajador,
            EmpleadoId, new DateOnly(2026, 1, 1), null, UserId);

    private static Marcaje CreateMarcaje(TipoMarcaje tipo, DateTime fechaHoraUtc, DateOnly fechaLocal)
        => Marcaje.Registrar(Guid.NewGuid(), EmpleadoId, tipo, fechaHoraUtc, fechaLocal, DeptId, UserId);

    // ── Validation: range > 31 days is rejected ───────────────────────────────

    [Fact]
    public async Task Handle_ValidationError_When_Range_Exceeds_31_Days()
    {
        var catalogos = new Mock<ICatalogosRepository>();
        var marcajes = new Mock<IMarcajeRepository>();
        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        var jornadaRepo = new Mock<IJornadaRepository>();

        var handler = new GetResumenJornadaDiariaHandler(
            catalogos.Object, marcajes.Object, asignaciones.Object, jornadaRepo.Object);

        var query = new GetResumenJornadaDiariaQuery(
            EmpleadoId,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 5));  // 35 days

        await Assert.ThrowsAsync<ValidationException>(
            () => handler.Handle(query, CancellationToken.None));
    }

    // ── Returns SinJornada when no assignment ─────────────────────────────────

    [Fact]
    public async Task Handle_Returns_SinJornada_When_No_Assignment()
    {
        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([CreateEmpleado()]);

        var marcajes = new Mock<IMarcajeRepository>();
        marcajes.Setup(m => m.GetHoyPorEmpleadoAsync(EmpleadoId, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AsignacionJornada?)null);

        var jornadaRepo = new Mock<IJornadaRepository>();

        var handler = new GetResumenJornadaDiariaHandler(
            catalogos.Object, marcajes.Object, asignaciones.Object, jornadaRepo.Object);

        // Monday 2026-06-29
        var result = await handler.Handle(
            new GetResumenJornadaDiariaQuery(EmpleadoId, new DateOnly(2026, 6, 29), new DateOnly(2026, 6, 29)),
            CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Estado.Should().Be(EstadoCumplimiento.SinJornada.ToString());
    }

    // ── Returns SinMarcas when assignment exists but no marcajes ─────────────

    [Fact]
    public async Task Handle_Returns_SinMarcas_When_Assignment_But_No_Marcajes()
    {
        var empleado = CreateEmpleado();
        var jornada = CreateJornada();
        var asignacion = CreateAsignacion();

        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([empleado]);

        var marcajes = new Mock<IMarcajeRepository>();
        marcajes.Setup(m => m.GetHoyPorEmpleadoAsync(EmpleadoId, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignacion);

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(JornadaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(jornada);

        var handler = new GetResumenJornadaDiariaHandler(
            catalogos.Object, marcajes.Object, asignaciones.Object, jornadaRepo.Object);

        // Monday 2026-06-29 → DiaSemana.Lunes
        var result = await handler.Handle(
            new GetResumenJornadaDiariaQuery(EmpleadoId, new DateOnly(2026, 6, 29), new DateOnly(2026, 6, 29)),
            CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Estado.Should().Be(EstadoCumplimiento.SinMarcas.ToString());
        result[0].TieneJornadaAsignada.Should().BeTrue();
    }

    // ── Full day (08:00–17:00 UTC winter) → Completa ─────────────────────────

    [Fact]
    public async Task Handle_Returns_Completa_For_Full_WorkDay()
    {
        var empleado = CreateEmpleado();
        var jornada = CreateJornada();
        var asignacion = CreateAsignacion();

        // 2026-06-29 is Monday (Chilean winter → UTC-4)
        // 08:00 local = 12:00 UTC; 17:00 local = 21:00 UTC
        var fecha = new DateOnly(2026, 6, 29);
        var entrada = CreateMarcaje(TipoMarcaje.Entrada, new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Utc), fecha);
        var salida  = CreateMarcaje(TipoMarcaje.Salida,  new DateTime(2026, 6, 29, 21, 0, 0, DateTimeKind.Utc), fecha);

        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([empleado]);

        var marcajeRepo = new Mock<IMarcajeRepository>();
        marcajeRepo.Setup(m => m.GetHoyPorEmpleadoAsync(EmpleadoId, fecha, It.IsAny<CancellationToken>()))
            .ReturnsAsync([entrada, salida]);

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, fecha, It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignacion);

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(JornadaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(jornada);

        var handler = new GetResumenJornadaDiariaHandler(
            catalogos.Object, marcajeRepo.Object, asignaciones.Object, jornadaRepo.Object);

        var result = await handler.Handle(
            new GetResumenJornadaDiariaQuery(EmpleadoId, fecha, fecha),
            CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Estado.Should().Be(EstadoCumplimiento.Completa.ToString());
        result[0].AtrasoMinutos.Should().Be(0);
        result[0].SalidaAnticipadaMinutos.Should().Be(0);
        result[0].ConAtraso.Should().BeFalse();
        result[0].MinutosTrabajados.Should().Be(540); // raw 9h
        result[0].MinutosEsperados.Should().Be(480);  // 9h - 60' colacion
    }

    // ── Multi-day range returns one item per day ──────────────────────────────

    [Fact]
    public async Task Handle_Returns_One_Item_Per_Day_In_Range()
    {
        var empleado = CreateEmpleado();

        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([empleado]);

        var marcajeRepo = new Mock<IMarcajeRepository>();
        marcajeRepo.Setup(m => m.GetHoyPorEmpleadoAsync(EmpleadoId, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AsignacionJornada?)null);

        var jornadaRepo = new Mock<IJornadaRepository>();

        var handler = new GetResumenJornadaDiariaHandler(
            catalogos.Object, marcajeRepo.Object, asignaciones.Object, jornadaRepo.Object);

        var result = await handler.Handle(
            new GetResumenJornadaDiariaQuery(EmpleadoId, new DateOnly(2026, 6, 29), new DateOnly(2026, 7, 3)),
            CancellationToken.None);

        result.Should().HaveCount(5);
    }
}

public class GetResumenEquipoJornadaHandlerTests
{
    private static readonly Guid DeptId = Guid.NewGuid();
    private static readonly Guid EmpleadoId = Guid.NewGuid();
    private static readonly Guid JornadaId = Guid.NewGuid();
    private static readonly Guid UserId = Guid.NewGuid();

    private static Jornada CreateJornada()
    {
        var j = Jornada.Crear(JornadaId, "Jornada Estándar", UserId, toleranciaAtrasoMinutos: 10);
        j.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        return j;
    }

    private static AsignacionJornada CreateAsignacion()
        => AsignacionJornada.Crear(
            Guid.NewGuid(), JornadaId, NivelAsignacionJornada.Departamento,
            DeptId, new DateOnly(2026, 1, 1), null, UserId);

    [Fact]
    public async Task Handle_Returns_Paginated_Team_Summary()
    {
        var fecha = new DateOnly(2026, 6, 29);
        // PrimerMarcaje: 12:00 UTC = 08:00 local (Mon, winter); UltimoMarcaje: 21:00 UTC = 17:00 local
        var resumen = new ResumenDepartamentoMarcaje(
            EmpleadoId, DeptId, fecha,
            TotalMarcajes: 2,
            PrimerMarcaje: new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Utc),
            UltimoMarcaje: new DateTime(2026, 6, 29, 21, 0, 0, DateTimeKind.Utc),
            UltimoTipo: TipoMarcaje.Salida);

        var marcajeRepo = new Mock<IMarcajeRepository>();
        marcajeRepo.Setup(m => m.GetResumenDepartamentoAsync(DeptId, fecha, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([resumen], 1));

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, fecha, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateAsignacion());

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(JornadaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateJornada());

        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([SeUsuari.Crear(EmpleadoId, "EMP001", "hash", departamentoId: DeptId)]);

        var handler = new GetResumenEquipoJornadaHandler(
            marcajeRepo.Object, asignaciones.Object, jornadaRepo.Object, catalogos.Object);

        var result = await handler.Handle(
            new GetResumenEquipoJornadaQuery(DeptId, fecha, Pagina: 1, Tamano: 20),
            CancellationToken.None);

        result.TotalItems.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.Items[0].EmpleadoId.Should().Be(EmpleadoId);
        result.Items[0].Estado.Should().Be(EstadoCumplimiento.Completa.ToString());
    }

    [Fact]
    public async Task Handle_Returns_Incompleta_When_LastType_Is_Entrada()
    {
        var fecha = new DateOnly(2026, 6, 29);
        var resumen = new ResumenDepartamentoMarcaje(
            EmpleadoId, DeptId, fecha,
            TotalMarcajes: 1,
            PrimerMarcaje: new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Utc),
            UltimoMarcaje: new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Utc),
            UltimoTipo: TipoMarcaje.Entrada);

        var marcajeRepo = new Mock<IMarcajeRepository>();
        marcajeRepo.Setup(m => m.GetResumenDepartamentoAsync(DeptId, fecha, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([resumen], 1));

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, fecha, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateAsignacion());

        var jornadaRepo = new Mock<IJornadaRepository>();
        jornadaRepo.Setup(r => r.GetByIdAsync(JornadaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateJornada());

        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([SeUsuari.Crear(EmpleadoId, "EMP001", "hash", departamentoId: DeptId)]);

        var handler = new GetResumenEquipoJornadaHandler(
            marcajeRepo.Object, asignaciones.Object, jornadaRepo.Object, catalogos.Object);

        var result = await handler.Handle(
            new GetResumenEquipoJornadaQuery(DeptId, fecha, Pagina: 1, Tamano: 20),
            CancellationToken.None);

        result.Items[0].Estado.Should().Be(EstadoCumplimiento.Incompleta.ToString());
    }

    // ── Fix A: PrimerMarcaje / UltimoMarcaje display in Chile local time ──────

    [Fact]
    public async Task Handle_PrimerMarcaje_And_UltimoMarcaje_Are_Formatted_As_Chile_Local_Time()
    {
        // Chilean winter (UTC-4): 11:30 UTC → 07:30 local; 21:00 UTC → 17:00 local
        var fecha = new DateOnly(2026, 6, 1); // Monday (winter)
        var resumen = new ResumenDepartamentoMarcaje(
            EmpleadoId, DeptId, fecha,
            TotalMarcajes: 2,
            PrimerMarcaje: new DateTime(2026, 6, 1, 11, 30, 0, DateTimeKind.Utc),
            UltimoMarcaje: new DateTime(2026, 6, 1, 21, 0, 0, DateTimeKind.Utc),
            UltimoTipo: TipoMarcaje.Salida);

        var marcajeRepo = new Mock<IMarcajeRepository>();
        marcajeRepo.Setup(m => m.GetResumenDepartamentoAsync(DeptId, fecha, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([resumen], 1));

        var asignaciones = new Mock<IAsignacionJornadaRepository>();
        asignaciones.Setup(a => a.GetAsignacionAplicableAsync(EmpleadoId, DeptId, fecha, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AsignacionJornada?)null);

        var jornadaRepo = new Mock<IJornadaRepository>();
        var catalogos = new Mock<ICatalogosRepository>();
        catalogos.Setup(c => c.GetUsuariosActivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([SeUsuari.Crear(EmpleadoId, "EMP001", "hash", departamentoId: DeptId)]);

        var handler = new GetResumenEquipoJornadaHandler(
            marcajeRepo.Object, asignaciones.Object, jornadaRepo.Object, catalogos.Object);

        var result = await handler.Handle(
            new GetResumenEquipoJornadaQuery(DeptId, fecha, Pagina: 1, Tamano: 20),
            CancellationToken.None);

        // Must display Chile local time, NOT UTC
        result.Items[0].PrimerMarcaje.Should().Be("07:30");   // 11:30 UTC − 4h
        result.Items[0].UltimoMarcaje.Should().Be("17:00");   // 21:00 UTC − 4h
    }
}
