using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Services;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetResumenEquipoJornada;

public record GetResumenEquipoJornadaQuery(
    Guid DepartamentoId,
    DateOnly Fecha,
    int Pagina,
    int Tamano) : IRequest<PaginatedResumenEquipoResponse>;

public class GetResumenEquipoJornadaValidator : AbstractValidator<GetResumenEquipoJornadaQuery>
{
    public GetResumenEquipoJornadaValidator()
    {
        RuleFor(x => x.DepartamentoId)
            .NotEmpty().WithMessage("El departamento es obligatorio.");

        RuleFor(x => x.Pagina)
            .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");

        RuleFor(x => x.Tamano)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class GetResumenEquipoJornadaHandler
    : IRequestHandler<GetResumenEquipoJornadaQuery, PaginatedResumenEquipoResponse>
{
    private readonly IMarcajeRepository _marcajes;
    private readonly IAsignacionJornadaRepository _asignaciones;
    private readonly IJornadaRepository _jornadas;
    private readonly ICatalogosRepository _catalogos;

    public GetResumenEquipoJornadaHandler(
        IMarcajeRepository marcajes,
        IAsignacionJornadaRepository asignaciones,
        IJornadaRepository jornadas,
        ICatalogosRepository catalogos)
    {
        _marcajes = marcajes;
        _asignaciones = asignaciones;
        _jornadas = jornadas;
        _catalogos = catalogos;
    }

    public async Task<PaginatedResumenEquipoResponse> Handle(
        GetResumenEquipoJornadaQuery query,
        CancellationToken ct)
    {
        // ── Validate ──────────────────────────────────────────────────────────
        var validator = new GetResumenEquipoJornadaValidator();
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        // ── Load team rollup from marcaje repository ──────────────────────────
        var (items, total) = await _marcajes.GetResumenDepartamentoAsync(
            query.DepartamentoId, query.Fecha, query.Pagina, query.Tamano, ct);

        // ── Load active users for name lookup ─────────────────────────────────
        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        var userMap = usuarios.ToDictionary(u => u.Id);

        var diaSemana = MapDiaSemana(query.Fecha.DayOfWeek);
        var dtoItems = new List<ResumenEquipoJornadaItemDto>(items.Count);

        // Cache jornada loads within this invocation to avoid N+1 when multiple
        // employees share the same jornada assignment.
        var jornadaCache = new Dictionary<Guid, Domain.Entities.RRHH.Jornada?>();

        foreach (var resumen in items)
        {
            var asignacion = await _asignaciones.GetAsignacionAplicableAsync(
                resumen.EmpleadoId, resumen.DepartamentoId, query.Fecha, ct);

            Domain.Entities.RRHH.Jornada? jornada = null;
            if (asignacion is not null)
            {
                if (!jornadaCache.TryGetValue(asignacion.JornadaId, out jornada))
                {
                    jornada = await _jornadas.GetByIdAsync(asignacion.JornadaId, ct);
                    jornadaCache[asignacion.JornadaId] = jornada;
                }
            }

            var bloque = jornada?.Bloques.FirstOrDefault(b => b.DiaSemana == diaSemana);

            // ── Lightweight rollup: uses first/last mark only ─────────────────
            // NOTE: This intentionally uses first/last precision, not full multi-pair.
            // Full precision is available via GetResumenJornadaDiaria per employee.
            int minutosEsperados = bloque?.MinutosLaborales ?? 0;
            bool tieneJornada = bloque is not null;

            int atrasoMinutos = 0;
            if (bloque is not null && resumen.PrimerMarcaje.HasValue)
            {
                var primeraEntradaLocal = JornadaTimeZone.ToLocalTimeOnly(resumen.PrimerMarcaje.Value);
                if (primeraEntradaLocal > bloque.HoraInicio)
                    atrasoMinutos = (int)(primeraEntradaLocal - bloque.HoraInicio).TotalMinutes;
            }

            var estado = DetermineEstadoEquipo(resumen, tieneJornada);

            userMap.TryGetValue(resumen.EmpleadoId, out var usuario);
            var nombre = usuario?.NombreCompleto ?? string.Empty;

            dtoItems.Add(new ResumenEquipoJornadaItemDto(
                EmpleadoId: resumen.EmpleadoId,
                NombreEmpleado: nombre,
                DepartamentoId: resumen.DepartamentoId,
                Fecha: query.Fecha.ToString("yyyy-MM-dd"),
                TieneJornadaAsignada: tieneJornada,
                PrimerMarcaje: resumen.PrimerMarcaje.HasValue
                    ? JornadaTimeZone.ToLocalTimeOnly(resumen.PrimerMarcaje.Value).ToString("HH:mm")
                    : null,
                UltimoMarcaje: resumen.UltimoMarcaje.HasValue
                    ? JornadaTimeZone.ToLocalTimeOnly(resumen.UltimoMarcaje.Value).ToString("HH:mm")
                    : null,
                MinutosEsperados: minutosEsperados,
                AtrasoMinutos: atrasoMinutos,
                Estado: estado.ToString()));
        }

        var totalPaginas = total == 0 ? 1 : (int)Math.Ceiling(total / (double)query.Tamano);

        return new PaginatedResumenEquipoResponse(dtoItems, total, query.Pagina, totalPaginas);
    }

    private static EstadoCumplimiento DetermineEstadoEquipo(
        Domain.Interfaces.ResumenDepartamentoMarcaje resumen,
        bool tieneJornada)
    {
        if (!tieneJornada)
            return EstadoCumplimiento.SinJornada;

        if (resumen.TotalMarcajes == 0 || !resumen.PrimerMarcaje.HasValue)
            return EstadoCumplimiento.SinMarcas;

        // If the last mark type is Entrada, the employee hasn't checked out yet
        if (resumen.UltimoTipo == Domain.Enums.TipoMarcaje.Entrada)
            return EstadoCumplimiento.Incompleta;

        return EstadoCumplimiento.Completa;
    }

    /// <summary>Maps System.DayOfWeek → domain DiaSemana.</summary>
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
