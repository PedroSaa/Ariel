using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Archivadores.Commands;

public record ActualizarArchivadorCommand(
    Guid ArchivadorId,
    string? Caja = null,
    string? Descripcion = null) : IRequest;

public class ActualizarArchivadorValidator : AbstractValidator<ActualizarArchivadorCommand>
{
    public ActualizarArchivadorValidator()
    {
        RuleFor(x => x.ArchivadorId).NotEmpty();
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Caja) || x.Descripcion != null)
            .WithMessage("Debe proporcionar al menos un campo para actualizar.");
    }
}

public class ActualizarArchivadorHandler : IRequestHandler<ActualizarArchivadorCommand>
{
    private readonly IArchivadorRepository _repo;

    public ActualizarArchivadorHandler(IArchivadorRepository repo) => _repo = repo;

    public async Task Handle(ActualizarArchivadorCommand cmd, CancellationToken ct)
    {
        var archivador = await _repo.GetByIdAsync(cmd.ArchivadorId, ct)
            ?? throw new KeyNotFoundException($"Archivador {cmd.ArchivadorId} no encontrado.");

        // Partial update via reflection (matching Expediente pattern)
        if (cmd.Caja != null && cmd.Caja != archivador.Caja)
            archivador.GetType().GetProperty("Caja")?.SetValue(archivador, cmd.Caja);

        if (cmd.Descripcion != null && cmd.Descripcion != archivador.Descripcion)
            archivador.GetType().GetProperty("Descripcion")?.SetValue(archivador, cmd.Descripcion);

        // Actualizar timestamp
        archivador.GetType().GetProperty("ActualizadoEn")?.SetValue(archivador, DateTime.UtcNow);

        await _repo.SaveAsync(archivador, ct);
    }
}
