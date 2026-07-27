using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Commands.CrearTareaDocumento;

public record CrearTareaDocumentoCommand(
    Guid DocumentoId,
    Guid UsuarioId,
    string Descripcion,
    Guid? AsignadoAId,
    string? Observacion,
    DateTime? FechaRespuesta,
    DateTime? FechaCumplimiento) : IRequest<Guid>;

public class CrearTareaDocumentoValidator : AbstractValidator<CrearTareaDocumentoCommand>
{
    public CrearTareaDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Descripcion).NotEmpty().WithMessage("La descripción de la tarea es obligatoria.");
        RuleFor(x => x.FechaRespuesta)
            .Must(BeNowOrFuture)
            .When(x => x.FechaRespuesta.HasValue)
            .WithMessage("La fecha de respuesta no puede ser menor que la actual.");
        RuleFor(x => x.FechaCumplimiento)
            .Must(BeNowOrFuture)
            .When(x => x.FechaCumplimiento.HasValue)
            .WithMessage("La fecha de cumplimiento no puede ser menor que la actual.");
    }

    private static bool BeNowOrFuture(DateTime? value)
    {
        if (!value.HasValue)
            return true;

        var utc = value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
        };

        return utc.Date >= DateTime.UtcNow.Date;
    }
}

public class CrearTareaDocumentoHandler : IRequestHandler<CrearTareaDocumentoCommand, Guid>
{
    private readonly IDocumentoRepository _repo;

    public CrearTareaDocumentoHandler(IDocumentoRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CrearTareaDocumentoCommand cmd, CancellationToken ct)
    {
        var documento = await _repo.GetDetalleAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        var mandante = await _repo.GetUsuarioByIdAsync(cmd.UsuarioId, ct)
            ?? throw new UnauthorizedAccessException("El usuario actual no existe o no está activo.");

        if (cmd.AsignadoAId.HasValue)
        {
            var asignado = await _repo.GetUsuarioByIdAsync(cmd.AsignadoAId.Value, ct);
            if (asignado is null)
                throw new KeyNotFoundException($"Usuario asignado {cmd.AsignadoAId.Value} no encontrado.");
        }

        var tarea = Tarea.Crear(
            documento.Id,
            cmd.Descripcion,
            mandante.Id,
            cmd.AsignadoAId,
            cmd.Observacion,
            cmd.FechaRespuesta,
            cmd.FechaCumplimiento);

        await _repo.AddTareaAsync(tarea, ct);
        return tarea.Id;
    }
}
