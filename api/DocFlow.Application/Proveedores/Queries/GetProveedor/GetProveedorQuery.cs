using DocFlow.Application.Proveedores.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Proveedores.Queries.GetProveedor;

public record GetProveedorQuery(Guid Id) : IRequest<ProveedorDto>;

public class GetProveedorHandler : IRequestHandler<GetProveedorQuery, ProveedorDto>
{
    private readonly IProveedorRepository _repo;

    public GetProveedorHandler(IProveedorRepository repo) => _repo = repo;

    public async Task<ProveedorDto> Handle(GetProveedorQuery q, CancellationToken ct)
    {
        var proveedor = await _repo.GetByIdAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Proveedor {q.Id} no encontrado.");

        return new ProveedorDto(
            proveedor.Id,
            proveedor.Rut.Formatted,
            proveedor.Nombre,
            proveedor.Giro,
            proveedor.Direccion,
            proveedor.Telefono,
            proveedor.Email,
            proveedor.Contacto,
            proveedor.Estado.ToString(),
            proveedor.CreadoEn.ToString("o"));
    }
}
