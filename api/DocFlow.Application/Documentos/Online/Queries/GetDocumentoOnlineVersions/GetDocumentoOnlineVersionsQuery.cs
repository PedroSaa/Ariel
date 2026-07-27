using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineVersions;

public record GetDocumentoOnlineVersionsQuery(Guid DocumentoOnlineId)
    : IRequest<IReadOnlyList<VersionDocumentoOnlineDto>>;

public class GetDocumentoOnlineVersionsValidator : AbstractValidator<GetDocumentoOnlineVersionsQuery>
{
    public GetDocumentoOnlineVersionsValidator()
    {
        RuleFor(x => x.DocumentoOnlineId)
            .NotEmpty().WithMessage("El DocumentoOnlineId es obligatorio.");
    }
}

public class GetDocumentoOnlineVersionsHandler
    : IRequestHandler<GetDocumentoOnlineVersionsQuery, IReadOnlyList<VersionDocumentoOnlineDto>>
{
    private readonly IDocumentoOnlineRepository _documentoOnlineRepo;

    public GetDocumentoOnlineVersionsHandler(IDocumentoOnlineRepository documentoOnlineRepo)
    {
        _documentoOnlineRepo = documentoOnlineRepo;
    }

    public async Task<IReadOnlyList<VersionDocumentoOnlineDto>> Handle(
        GetDocumentoOnlineVersionsQuery query, CancellationToken ct)
    {
        // Verificar que el DocumentoOnline existe
        var documentoOnline = await _documentoOnlineRepo
            .GetByIdAsync(query.DocumentoOnlineId, ct);

        if (documentoOnline is null)
            throw new KeyNotFoundException(
                $"DocumentoOnline {query.DocumentoOnlineId} no encontrado.");

        // Obtener versiones (el repositorio ya las ordena por VersionNumero DESC)
        var versiones = await _documentoOnlineRepo
            .GetVersionesAsync(query.DocumentoOnlineId, ct);

        return versiones
            .Select(v => new VersionDocumentoOnlineDto
            {
                VersionNumero = v.VersionNumero,
                FechaCreacion = v.FechaCreacion,
                CreadoPor = v.CreadoPor?.NombreCompleto ?? "Sistema",
                TamanoBytes = v.TamanoBytes,
            })
            .ToList();
    }
}
