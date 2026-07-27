using DocFlow.Application.Marcajes.Commands.RegistrarMarcaje;
using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Marcajes.Queries.GetMarcajesHoy;

public record GetMarcajesHoyQuery(Guid EmpleadoId) : IRequest<IReadOnlyList<MarcajeDto>>;

public class GetMarcajesHoyQueryValidator : AbstractValidator<GetMarcajesHoyQuery>
{
    public GetMarcajesHoyQueryValidator()
    {
        RuleFor(x => x.EmpleadoId)
            .NotEmpty().WithMessage("El empleado es obligatorio.");
    }
}

public class GetMarcajesHoyQueryHandler : IRequestHandler<GetMarcajesHoyQuery, IReadOnlyList<MarcajeDto>>
{
    private readonly IMarcajeRepository _marcajes;
    private readonly ICatalogosRepository _catalogos;

    public GetMarcajesHoyQueryHandler(IMarcajeRepository marcajes, ICatalogosRepository catalogos)
    {
        _marcajes = marcajes;
        _catalogos = catalogos;
    }

    public async Task<IReadOnlyList<MarcajeDto>> Handle(GetMarcajesHoyQuery query, CancellationToken ct)
    {
        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        if (!usuarios.Any(u => u.Id == query.EmpleadoId))
            throw new ValidationException("El empleado no existe o está inactivo.");

        var fechaLocal = DateOnly.FromDateTime(DateTime.UtcNow);
        var items = await _marcajes.GetHoyPorEmpleadoAsync(query.EmpleadoId, fechaLocal, ct);

        return items.Select(RegistrarMarcajeCommandHandler.Map).ToList();
    }
}
