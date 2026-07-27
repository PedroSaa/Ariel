using DocFlow.Application.Proveedores.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Proveedores.Queries.ListProveedores;

public record ListProveedoresQuery(
    string? Search = null,
    int Page = 1,
    int PageSize = 20,
    bool IncluirInactivos = false
) : IRequest<PaginatedProveedoresResponse>;

public class ListProveedoresValidator : AbstractValidator<ListProveedoresQuery>
{
    public ListProveedoresValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("La página debe ser mayor o igual a 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class ListProveedoresHandler : IRequestHandler<ListProveedoresQuery, PaginatedProveedoresResponse>
{
    private readonly IProveedorRepository _repo;

    public ListProveedoresHandler(IProveedorRepository repo) => _repo = repo;

    public async Task<PaginatedProveedoresResponse> Handle(ListProveedoresQuery q, CancellationToken ct)
    {
        var (items, total) = await _repo.GetListAsync(
            q.Search,
            q.Page,
            q.PageSize,
            q.IncluirInactivos,
            ct);

        var dtos = items.Select(p => new ProveedorListItemDto(
            p.Id,
            p.Rut.Formatted,
            p.Nombre,
            p.Giro,
            p.Estado.ToString()
        )).ToList();

        var totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.PageSize);

        return new PaginatedProveedoresResponse(dtos, total, q.Page, totalPaginas);
    }
}
