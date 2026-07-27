using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Proveedores.Commands.DesactivarProveedor;

/// <summary>
/// Deactivates a provider. Idempotent — if already inactive, returns 200 no-op.
/// </summary>
public record DesactivarProveedorCommand(Guid Id) : IRequest;

public class DesactivarProveedorHandler : IRequestHandler<DesactivarProveedorCommand>
{
    private readonly IProveedorRepository _repo;

    public DesactivarProveedorHandler(IProveedorRepository repo) => _repo = repo;

    public async Task Handle(DesactivarProveedorCommand cmd, CancellationToken ct)
    {
        var proveedor = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Proveedor {cmd.Id} no encontrado.");

        proveedor.Desactivar();

        await _repo.UpdateAsync(proveedor, ct);
    }
}
