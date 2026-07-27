using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineFields;

public record GetDocumentoOnlineFieldsQuery(Guid DocumentoId)
    : IRequest<IReadOnlyList<CampoDinamicoDto>>;

public class GetDocumentoOnlineFieldsValidator : AbstractValidator<GetDocumentoOnlineFieldsQuery>
{
    public GetDocumentoOnlineFieldsValidator()
    {
        RuleFor(x => x.DocumentoId)
            .NotEmpty().WithMessage("El DocumentoId es obligatorio.");
    }
}

public class GetDocumentoOnlineFieldsHandler
    : IRequestHandler<GetDocumentoOnlineFieldsQuery, IReadOnlyList<CampoDinamicoDto>>
{
    private readonly IDocumentoRepository _documentoRepo;

    public GetDocumentoOnlineFieldsHandler(IDocumentoRepository documentoRepo)
    {
        _documentoRepo = documentoRepo;
    }

    public async Task<IReadOnlyList<CampoDinamicoDto>> Handle(
        GetDocumentoOnlineFieldsQuery query, CancellationToken ct)
    {
        var documento = await _documentoRepo.GetDetalleAsync(query.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {query.DocumentoId} no encontrado.");

        return new List<CampoDinamicoDto>
        {
            new()
            {
                Nombre = "fecha",
                Valor = documento.FechaDocumento.ToString("dd/MM/yyyy"),
                Tipo = "fecha",
            },
            new()
            {
                Nombre = "numeroDocumento",
                Valor = documento.Numero,
                Tipo = "texto",
            },
            new()
            {
                Nombre = "remitente",
                Valor = documento.Remitente,
                Tipo = "texto",
            },
            new()
            {
                Nombre = "destinatario",
                Valor = documento.Destinatario?.NombreCompleto
                        ?? documento.DepartamentoDestino?.Nombre
                        ?? "—",
                Tipo = "texto",
            },
            new()
            {
                Nombre = "formato",
                Valor = documento.Formato.ToString(),
                Tipo = "texto",
            },
        };
    }
}
