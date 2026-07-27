using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Commands.SaveDocumentoOnline;

public record SaveDocumentoOnlineCommand(
    Guid DocumentoId,
    Guid DocumentoOnlineId,
    Guid UsuarioId,
    string ContenidoRuta,
    long TamanoBytes) : IRequest<SaveResultDto>;

public class SaveDocumentoOnlineValidator : AbstractValidator<SaveDocumentoOnlineCommand>
{
    public SaveDocumentoOnlineValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty().WithMessage("El DocumentoId es obligatorio.");
        RuleFor(x => x.DocumentoOnlineId).NotEmpty().WithMessage("El DocumentoOnlineId es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El UsuarioId es obligatorio.");
        RuleFor(x => x.ContenidoRuta).NotEmpty().WithMessage("La ruta del contenido es obligatoria.");
        RuleFor(x => x.TamanoBytes).GreaterThan(0).WithMessage("El tamaño debe ser mayor a 0.");
        RuleFor(x => x.TamanoBytes).LessThanOrEqualTo(50 * 1024 * 1024)
            .WithMessage("El archivo excede el límite máximo de 50 MB.");
    }
}

public class SaveDocumentoOnlineHandler : IRequestHandler<SaveDocumentoOnlineCommand, SaveResultDto>
{
    private readonly IDocumentoOnlineRepository _repo;

    public SaveDocumentoOnlineHandler(IDocumentoOnlineRepository repo) => _repo = repo;

    public async Task<SaveResultDto> Handle(SaveDocumentoOnlineCommand cmd, CancellationToken ct)
    {
        // 1. Cargar DocumentoOnline
        var documentoOnline = await _repo.GetByIdAsync(cmd.DocumentoOnlineId, ct)
            ?? throw new KeyNotFoundException($"DocumentoOnline {cmd.DocumentoOnlineId} no encontrado.");

        // 2. Verificar pertenencia al Documento
        if (documentoOnline.DocumentoId != cmd.DocumentoId)
            throw new InvalidOperationException(
                $"El DocumentoOnline {cmd.DocumentoOnlineId} no pertenece al Documento {cmd.DocumentoId}.");

        // 3. Crear nueva versión
        var nuevoNumeroVersion = documentoOnline.VersionActual + 1;
        var version = VersionDocumentoOnline.Crear(
            cmd.DocumentoOnlineId,
            nuevoNumeroVersion,
            cmd.ContenidoRuta,
            cmd.TamanoBytes,
            cmd.UsuarioId);

        await _repo.AddVersionAsync(version, ct);

        // 4. Actualizar entidad DocumentoOnline
        documentoOnline.RegistrarGuardado(cmd.UsuarioId);
        await _repo.SaveAsync(documentoOnline, ct);

        // 5. Crear Adjunto automático vinculado al Documento
        var adjunto = Adjunto.Crear(
            cmd.DocumentoId,
            $"version_{nuevoNumeroVersion}.docx",
            cmd.ContenidoRuta,
            cmd.TamanoBytes);

        await _repo.AddAdjuntoAsync(adjunto, ct);

        return new SaveResultDto
        {
            Success = true,
            VersionNumero = nuevoNumeroVersion,
            Estado = documentoOnline.ContenidoEstado.ToString(),
        };
    }
}
