using DocFlow.Application.Marcajes.Commands.RegistrarMarcaje;
using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Marcajes.Queries.GetMarcajesHistorial;

public record GetMarcajesHistorialQuery(
    Guid EmpleadoId,
    int Pagina = 1,
    int TamanoPagina = 20) : IRequest<PaginatedMarcajesResponse>;

public class GetMarcajesHistorialQueryValidator : AbstractValidator<GetMarcajesHistorialQuery>
{
    public GetMarcajesHistorialQueryValidator()
    {
        RuleFor(x => x.EmpleadoId)
            .NotEmpty().WithMessage("El empleado es obligatorio.");

        RuleFor(x => x.Pagina)
            .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");

        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class GetMarcajesHistorialQueryHandler : IRequestHandler<GetMarcajesHistorialQuery, PaginatedMarcajesResponse>
{
    private readonly IMarcajeRepository _marcajes;
    private readonly ICatalogosRepository _catalogos;

    public GetMarcajesHistorialQueryHandler(IMarcajeRepository marcajes, ICatalogosRepository catalogos)
    {
        _marcajes = marcajes;
        _catalogos = catalogos;
    }

    public async Task<PaginatedMarcajesResponse> Handle(GetMarcajesHistorialQuery query, CancellationToken ct)
    {
        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        if (!usuarios.Any(u => u.Id == query.EmpleadoId))
            throw new ValidationException("El empleado no existe o está inactivo.");

        var (items, total) = await _marcajes.GetHistorialPorEmpleadoAsync(
            query.EmpleadoId,
            query.Pagina,
            query.TamanoPagina,
            ct);

        var dtos = items.Select(RegistrarMarcajeCommandHandler.Map).ToList();
        var totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / query.TamanoPagina);

        return new PaginatedMarcajesResponse(dtos, total, query.Pagina, totalPaginas);
    }
}
