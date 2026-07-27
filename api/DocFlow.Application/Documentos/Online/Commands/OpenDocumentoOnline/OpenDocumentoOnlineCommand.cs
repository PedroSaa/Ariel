using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Commands.OpenDocumentoOnline;

public record OpenDocumentoOnlineCommand(Guid DocumentoId, Guid UsuarioId) : IRequest<DocumentoOnlineConfigDto>;

public class OpenDocumentoOnlineValidator : AbstractValidator<OpenDocumentoOnlineCommand>
{
    public OpenDocumentoOnlineValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty().WithMessage("El DocumentoId es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El UsuarioId es obligatorio.");
    }
}

public class OpenDocumentoOnlineHandler : IRequestHandler<OpenDocumentoOnlineCommand, DocumentoOnlineConfigDto>
{
    private readonly IDocumentoOnlineRepository _documentoOnlineRepo;
    private readonly IDocumentoRepository _documentoRepo;
    private readonly IPlantillaResolver _plantillaResolver;

    public OpenDocumentoOnlineHandler(
        IDocumentoOnlineRepository documentoOnlineRepo,
        IDocumentoRepository documentoRepo,
        IPlantillaResolver plantillaResolver)
    {
        _documentoOnlineRepo = documentoOnlineRepo;
        _documentoRepo = documentoRepo;
        _plantillaResolver = plantillaResolver;
    }

    public async Task<DocumentoOnlineConfigDto> Handle(OpenDocumentoOnlineCommand cmd, CancellationToken ct)
    {
        // 1. Cargar Documento
        var documento = await _documentoRepo.GetDetalleAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        // 2. Resolver plantilla según formato del documento
        var plantillaRuta = _plantillaResolver.Resolve(documento.Formato);
        if (plantillaRuta is null)
            throw new KeyNotFoundException($"No se encontró plantilla para el formato {documento.Formato}.");

        // 3. Obtener o crear DocumentoOnline
        var documentoOnline = await _documentoOnlineRepo.GetByDocumentoIdAsync(cmd.DocumentoId, ct);

        if (documentoOnline is null)
        {
            documentoOnline = DocumentoOnline.Crear(
                Guid.NewGuid(),
                cmd.DocumentoId,
                plantillaRuta);

            await _documentoOnlineRepo.SaveAsync(documentoOnline, ct);

            // Recargar desde el repo para obtener datos persistidos (Versiones vacía, etc.)
            documentoOnline = await _documentoOnlineRepo.GetByDocumentoIdAsync(cmd.DocumentoId, ct)
                ?? throw new InvalidOperationException("No se pudo recuperar el DocumentoOnline recién creado.");
        }

        // 4. Construir config del editor
        var editorKey = $"{documentoOnline.Id}_{documentoOnline.VersionActual}";

        return new DocumentoOnlineConfigDto
        {
            DocumentoOnlineId = documentoOnline.Id,
            DocumentoId = cmd.DocumentoId,
            EditorUrl = string.Empty,       // Phase 5: appsettings OnlyOffice:DocumentServerUrl
            DocumentUrl = string.Empty,      // Phase 5: URL para servir el .docx
            CallbackUrl = string.Empty,      // Phase 5: URL del callback
            EditorKey = editorKey,
            Permissions = "edit",
            VersionActual = documentoOnline.VersionActual,
            Estado = documentoOnline.ContenidoEstado.ToString(),
        };
    }
}
