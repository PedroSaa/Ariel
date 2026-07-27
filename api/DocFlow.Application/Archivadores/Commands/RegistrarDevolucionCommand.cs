using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Archivadores.Commands;

public record RegistrarDevolucionCommand(
    Guid ArchivadorId) : IRequest;

public class RegistrarDevolucionValidator : AbstractValidator<RegistrarDevolucionCommand>
{
    public RegistrarDevolucionValidator()
    {
        RuleFor(x => x.ArchivadorId).NotEmpty().WithMessage("El archivador es obligatorio.");
    }
}

public class RegistrarDevolucionHandler : IRequestHandler<RegistrarDevolucionCommand>
{
    private readonly IArchivadorRepository _repo;

    public RegistrarDevolucionHandler(IArchivadorRepository repo) => _repo = repo;

    public async Task Handle(RegistrarDevolucionCommand cmd, CancellationToken ct)
    {
        // Validar que el archivador existe
        var archivador = await _repo.GetByIdAsync(cmd.ArchivadorId, ct)
            ?? throw new KeyNotFoundException($"Archivador {cmd.ArchivadorId} no encontrado.");

        // Validar que hay préstamo activo
        var prestamoActivo = await _repo.GetPrestamoActivoAsync(cmd.ArchivadorId, ct)
            ?? throw new ValidationException($"El archivador {cmd.ArchivadorId} no tiene un préstamo activo.");

        // Transición de estado: EnPrestamo → Activo (archivador)
        archivador.Devolver();

        // Transición de estado: Activo → Devuelto (préstamo)
        prestamoActivo.Devolver();

        await _repo.SaveAsync(archivador, ct);
        await _repo.UpdatePrestamoAsync(prestamoActivo, ct);
    }
}
