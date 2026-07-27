using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Services;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetResumenJornadaDiaria;

public record GetResumenJornadaDiariaQuery(
    Guid EmpleadoId,
    DateOnly FechaDesde,
    DateOnly FechaHasta) : IRequest<IReadOnlyList<ResumenJornadaDiaDto>>;

public class GetResumenJornadaDiariaValidator : AbstractValidator<GetResumenJornadaDiariaQuery>
{
    public GetResumenJornadaDiariaValidator()
    {
        RuleFor(x => x.EmpleadoId)
            .NotEmpty().WithMessage("El empleado es obligatorio.");

        RuleFor(x => x.FechaDesde)
            .LessThanOrEqualTo(x => x.FechaHasta)
            .WithMessage("La fecha de inicio no puede ser posterior a la fecha de término.");

        RuleFor(x => x)
            .Must(x => (x.FechaHasta.DayNumber - x.FechaDesde.DayNumber) <= 31)
            .WithMessage("El rango de fechas no puede superar 31 días.");
    }
}

public class GetResumenJornadaDiariaHandler
    : IRequestHandler<GetResumenJornadaDiariaQuery, IReadOnlyList<ResumenJornadaDiaDto>>
{
    private readonly ICatalogosRepository _catalogos;
    private readonly IMarcajeRepository _marcajes;
    private readonly IAsignacionJornadaRepository _asignaciones;
    private readonly IJornadaRepository _jornadas;

    public GetResumenJornadaDiariaHandler(
        ICatalogosRepository catalogos,
        IMarcajeRepository marcajes,
        IAsignacionJornadaRepository asignaciones,
        IJornadaRepository jornadas)
    {
        _catalogos = catalogos;
        _marcajes = marcajes;
        _asignaciones = asignaciones;
        _jornadas = jornadas;
    }

    public async Task<IReadOnlyList<ResumenJornadaDiaDto>> Handle(
        GetResumenJornadaDiariaQuery query,
        CancellationToken ct)
    {
        // ── Validate ──────────────────────────────────────────────────────────
        var validator = new GetResumenJornadaDiariaValidator();
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        // ── Resolve employee DepartamentoId ───────────────────────────────────
        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        var empleado = usuarios.FirstOrDefault(u => u.Id == query.EmpleadoId)
            ?? throw new KeyNotFoundException($"Empleado {query.EmpleadoId} no encontrado o inactivo.");

        Guid? deptIdBase = empleado.DepartamentoId;

        // ── Process each date in range ────────────────────────────────────────
        var results = new List<ResumenJornadaDiaDto>();
        var current = query.FechaDesde;

        // Cache jornada loads within this invocation to avoid N+1 when the same
        // jornada applies to multiple days in the requested range.
        var jornadaCache = new Dictionary<Guid, Domain.Entities.RRHH.Jornada?>();

        while (current <= query.FechaHasta)
        {
            var dto = await ComputeDayAsync(query.EmpleadoId, deptIdBase, current, jornadaCache, ct);
            results.Add(dto);
            current = current.AddDays(1);
        }

        return results;
    }

    private async Task<ResumenJornadaDiaDto> ComputeDayAsync(
        Guid empleadoId,
        Guid? deptId,
        DateOnly fecha,
        Dictionary<Guid, Domain.Entities.RRHH.Jornada?> jornadaCache,
        CancellationToken ct)
    {
        var diaSemana = MapDiaSemana(fecha.DayOfWeek);

        // ── Resolve assignment ────────────────────────────────────────────────
        if (!deptId.HasValue || deptId.Value == Guid.Empty)
        {
            return SinJornadaDto(empleadoId, fecha, diaSemana);
        }

        var asignacion = await _asignaciones.GetAsignacionAplicableAsync(
            empleadoId, deptId.Value, fecha, ct);

        if (asignacion is null)
            return SinJornadaDto(empleadoId, fecha, diaSemana);

        // ── Load jornada bloque (cached) ──────────────────────────────────────
        if (!jornadaCache.TryGetValue(asignacion.JornadaId, out var jornada))
        {
            jornada = await _jornadas.GetByIdAsync(asignacion.JornadaId, ct);
            jornadaCache[asignacion.JornadaId] = jornada;
        }
        var bloque = jornada?.Bloques.FirstOrDefault(b => b.DiaSemana == diaSemana);

        // ── Load marks ────────────────────────────────────────────────────────
        var marcajesDay = await _marcajes.GetHoyPorEmpleadoAsync(empleadoId, fecha, ct);

        // Convert UTC → local TimeOnly pairs, ordered by FechaHora
        var pares = marcajesDay
            .OrderBy(m => m.FechaHora)
            .Select(m => (JornadaTimeZone.ToLocalTimeOnly(m.FechaHora), m.Tipo))
            .ToList();

        // ── Calculate ─────────────────────────────────────────────────────────
        var tolerancia = jornada?.ToleranciaAtrasoMinutos ?? 0;
        var calc = CalculadoraCumplimientoJornada.Calcular(pares, bloque, tolerancia);

        return new ResumenJornadaDiaDto(
            Fecha: fecha.ToString("yyyy-MM-dd"),
            EmpleadoId: empleadoId,
            TieneJornadaAsignada: bloque is not null,
            DiaSemana: diaSemana.ToString(),
            HoraInicioEsperada: bloque?.HoraInicio.ToString("HH:mm"),
            HoraFinEsperada: bloque?.HoraFin.ToString("HH:mm"),
            MinutosEsperados: calc.MinutosEsperados,
            MinutosTrabajados: calc.MinutosTrabajados,
            AtrasoMinutos: calc.AtrasoMinutos,
            SalidaAnticipadaMinutos: calc.SalidaAnticipadaMinutos,
            Estado: calc.Estado.ToString(),
            ConAtraso: calc.ConAtraso);
    }

    private static ResumenJornadaDiaDto SinJornadaDto(Guid empleadoId, DateOnly fecha, DiaSemana diaSemana)
        => new(
            Fecha: fecha.ToString("yyyy-MM-dd"),
            EmpleadoId: empleadoId,
            TieneJornadaAsignada: false,
            DiaSemana: diaSemana.ToString(),
            HoraInicioEsperada: null,
            HoraFinEsperada: null,
            MinutosEsperados: 0,
            MinutosTrabajados: 0,
            AtrasoMinutos: 0,
            SalidaAnticipadaMinutos: 0,
            Estado: EstadoCumplimiento.SinJornada.ToString(),
            ConAtraso: false);

    /// <summary>
    /// Maps System.DayOfWeek → domain DiaSemana.
    /// System.DayOfWeek.Sunday = 0; DiaSemana.Domingo = 7.
    /// </summary>
    private static DiaSemana MapDiaSemana(DayOfWeek dow) => dow switch
    {
        DayOfWeek.Monday    => DiaSemana.Lunes,
        DayOfWeek.Tuesday   => DiaSemana.Martes,
        DayOfWeek.Wednesday => DiaSemana.Miercoles,
        DayOfWeek.Thursday  => DiaSemana.Jueves,
        DayOfWeek.Friday    => DiaSemana.Viernes,
        DayOfWeek.Saturday  => DiaSemana.Sabado,
        DayOfWeek.Sunday    => DiaSemana.Domingo,
        _ => throw new ArgumentOutOfRangeException(nameof(dow))
    };
}
