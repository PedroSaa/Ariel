using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Archivadores.Commands;

public record DeleteArchivadorCommand(
    Guid ArchivadorId) : IRequest;

public class DeleteArchivadorValidator : AbstractValidator<DeleteArchivadorCommand>
{
    public DeleteArchivadorValidator()
    {
        RuleFor(x => x.ArchivadorId).NotEmpty().WithMessage("El archivador es obligatorio.");
    }
}

public class DeleteArchivadorHandler : IRequestHandler<DeleteArchivadorCommand>
{
    private readonly IArchivadorRepository _repo;

    public DeleteArchivadorHandler(IArchivadorRepository repo) => _repo = repo;

    public async Task Handle(DeleteArchivadorCommand cmd, CancellationToken ct)
    {
        // Validar que el archivador existe
        var archivador = await _repo.GetByIdAsync(cmd.ArchivadorId, ct)
            ?? throw new KeyNotFoundException($"Archivador {cmd.ArchivadorId} no encontrado.");

        // Validar que no hay préstamo activo
        var prestamoActivo = await _repo.GetPrestamoActivoAsync(cmd.ArchivadorId, ct);
        if (prestamoActivo != null)
            throw new ValidationException(
                $"No se puede desactivar el archivador porque tiene un préstamo activo (PrestamoId: {prestamoActivo.Id}).");

        // Desactivar: cambiar estado a Inactivo (reflection para respetar private set)
        archivador.GetType().GetProperty("Estado")?.SetValue(archivador, EstadoArchivador.Inactivo);
        archivador.GetType().GetProperty("ActualizadoEn")?.SetValue(archivador, DateTime.UtcNow);

        await _repo.SaveAsync(archivador, ct);
    }
}
