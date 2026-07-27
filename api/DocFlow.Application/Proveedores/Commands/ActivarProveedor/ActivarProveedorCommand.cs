using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Proveedores.Commands.ActivarProveedor;

/// <summary>
/// Activates a provider. Idempotent — if already active, returns 200 no-op.
/// </summary>
public record ActivarProveedorCommand(Guid Id) : IRequest;

public class ActivarProveedorHandler : IRequestHandler<ActivarProveedorCommand>
{
    private readonly IProveedorRepository _repo;

    public ActivarProveedorHandler(IProveedorRepository repo) => _repo = repo;

    public async Task Handle(ActivarProveedorCommand cmd, CancellationToken ct)
    {
        var proveedor = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Proveedor {cmd.Id} no encontrado.");

        proveedor.Activar();

        await _repo.UpdateAsync(proveedor, ct);
    }
}
