using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Queries.GetCurrentDocumentoOnline;

public record GetCurrentDocumentoOnlineQuery(Guid DocumentoId)
    : IRequest<DocumentoOnlineResponseDto>;

public class GetCurrentDocumentoOnlineValidator : AbstractValidator<GetCurrentDocumentoOnlineQuery>
{
    public GetCurrentDocumentoOnlineValidator()
    {
        RuleFor(x => x.DocumentoId)
            .NotEmpty().WithMessage("El DocumentoId es obligatorio.");
    }
}

public class GetCurrentDocumentoOnlineHandler
    : IRequestHandler<GetCurrentDocumentoOnlineQuery, DocumentoOnlineResponseDto>
{
    private readonly IDocumentoOnlineRepository _documentoOnlineRepo;

    public GetCurrentDocumentoOnlineHandler(IDocumentoOnlineRepository documentoOnlineRepo)
    {
        _documentoOnlineRepo = documentoOnlineRepo;
    }

    public async Task<DocumentoOnlineResponseDto> Handle(
        GetCurrentDocumentoOnlineQuery query, CancellationToken ct)
    {
        var documentoOnline = await _documentoOnlineRepo
            .GetByDocumentoIdAsync(query.DocumentoId, ct);

        if (documentoOnline is null)
            throw new KeyNotFoundException(
                $"No existe DocumentoOnline para el Documento {query.DocumentoId}.");

        return new DocumentoOnlineResponseDto
        {
            Estado = documentoOnline.ContenidoEstado.ToString(),
            VersionActual = documentoOnline.VersionActual,
            EditorUrl = string.Empty,       // Phase 5: configurable vía appsettings
            EditadoPor = documentoOnline.EditadoPor?.NombreCompleto,
            FechaEdicion = documentoOnline.FechaEdicion,
        };
    }
}
