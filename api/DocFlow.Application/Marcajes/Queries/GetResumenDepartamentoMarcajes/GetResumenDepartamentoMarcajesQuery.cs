using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Marcajes.Queries.GetResumenDepartamentoMarcajes;

public record GetResumenDepartamentoMarcajesQuery(
    Guid DepartamentoId,
    DateOnly FechaLocal,
    int Pagina = 1,
    int TamanoPagina = 20) : IRequest<PaginatedResumenDepartamentoMarcajesResponse>;

public class GetResumenDepartamentoMarcajesQueryValidator : AbstractValidator<GetResumenDepartamentoMarcajesQuery>
{
    public GetResumenDepartamentoMarcajesQueryValidator()
    {
        RuleFor(x => x.DepartamentoId)
            .NotEmpty().WithMessage("El departamento es obligatorio.");

        RuleFor(x => x.Pagina)
            .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");

        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class GetResumenDepartamentoMarcajesQueryHandler
    : IRequestHandler<GetResumenDepartamentoMarcajesQuery, PaginatedResumenDepartamentoMarcajesResponse>
{
    private readonly IMarcajeRepository _marcajes;
    private readonly ICatalogosRepository _catalogos;

    public GetResumenDepartamentoMarcajesQueryHandler(IMarcajeRepository marcajes, ICatalogosRepository catalogos)
    {
        _marcajes = marcajes;
        _catalogos = catalogos;
    }

    public async Task<PaginatedResumenDepartamentoMarcajesResponse> Handle(GetResumenDepartamentoMarcajesQuery query, CancellationToken ct)
    {
        var departamentos = await _catalogos.GetDepartamentosActivosAsync(ct);
        if (!departamentos.Any(d => d.Id == query.DepartamentoId))
            throw new ValidationException("El departamento no existe o está inactivo.");

        var (items, total) = await _marcajes.GetResumenDepartamentoAsync(
            query.DepartamentoId,
            query.FechaLocal,
            query.Pagina,
            query.TamanoPagina,
            ct);

        var dtos = items
            .Select(item => new ResumenDepartamentoMarcajeDto(
                item.EmpleadoId,
                item.DepartamentoId,
                item.FechaLocal,
                item.TotalMarcajes,
                item.PrimerMarcaje,
                item.UltimoMarcaje,
                item.UltimoTipo?.ToString().ToLowerInvariant()))
            .ToList();

        var totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / query.TamanoPagina);

        return new PaginatedResumenDepartamentoMarcajesResponse(dtos, total, query.Pagina, totalPaginas);
    }
}
