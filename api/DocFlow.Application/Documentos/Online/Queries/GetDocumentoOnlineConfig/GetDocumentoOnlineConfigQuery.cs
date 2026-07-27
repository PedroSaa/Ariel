using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineConfig;

public record GetDocumentoOnlineConfigQuery(Guid DocumentoId, Guid UsuarioId)
    : IRequest<DocumentoOnlineConfigDto>;

public class GetDocumentoOnlineConfigValidator : AbstractValidator<GetDocumentoOnlineConfigQuery>
{
    public GetDocumentoOnlineConfigValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty().WithMessage("El DocumentoId es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El UsuarioId es obligatorio.");
    }
}

public class GetDocumentoOnlineConfigHandler
    : IRequestHandler<GetDocumentoOnlineConfigQuery, DocumentoOnlineConfigDto>
{
    private readonly IDocumentoOnlineRepository _documentoOnlineRepo;
    private readonly IDocumentoRepository _documentoRepo;
    private readonly IPlantillaResolver _plantillaResolver;

    public GetDocumentoOnlineConfigHandler(
        IDocumentoOnlineRepository documentoOnlineRepo,
        IDocumentoRepository documentoRepo,
        IPlantillaResolver plantillaResolver)
    {
        _documentoOnlineRepo = documentoOnlineRepo;
        _documentoRepo = documentoRepo;
        _plantillaResolver = plantillaResolver;
    }

    public async Task<DocumentoOnlineConfigDto> Handle(
        GetDocumentoOnlineConfigQuery query, CancellationToken ct)
    {
        // 1. Cargar DocumentoOnline con sus versiones
        var documentoOnline = await _documentoOnlineRepo
            .GetByDocumentoIdAsync(query.DocumentoId, ct);

        if (documentoOnline is null)
            throw new KeyNotFoundException(
                $"No existe DocumentoOnline para el Documento {query.DocumentoId}.");

        // 2. Cargar Documento padre (para obtener Formato)
        var documento = await _documentoRepo.GetDetalleAsync(query.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {query.DocumentoId} no encontrado.");

        // 3. Resolver plantilla
        var plantillaRuta = _plantillaResolver.Resolve(documento.Formato);
        if (plantillaRuta is null)
            throw new KeyNotFoundException(
                $"No se encontró plantilla para el formato {documento.Formato}.");

        // 4. Construir config del editor
        var editorKey = $"{documentoOnline.Id}_{documentoOnline.VersionActual}";

        return new DocumentoOnlineConfigDto
        {
            DocumentoOnlineId = documentoOnline.Id,
            DocumentoId = query.DocumentoId,
            EditorUrl = string.Empty,       // Phase 5: configurable vía appsettings
            DocumentUrl = string.Empty,      // Phase 5: URL para servir el .docx
            CallbackUrl = string.Empty,      // Phase 5: URL del callback
            EditorKey = editorKey,
            Permissions = "edit",
            VersionActual = documentoOnline.VersionActual,
            Estado = documentoOnline.ContenidoEstado.ToString(),
        };
    }
}
