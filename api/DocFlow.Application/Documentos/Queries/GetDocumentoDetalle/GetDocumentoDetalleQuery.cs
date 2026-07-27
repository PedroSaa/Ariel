using DocFlow.Application.Bandeja.DTOs;
using MediatR;

namespace DocFlow.Application.Documentos.Queries.GetDocumentoDetalle;

public record GetDocumentoDetalleQuery(Guid Id) : IRequest<DocumentoDetalleDto>;
