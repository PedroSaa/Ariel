using DocFlow.Application.Bandeja.DTOs;
using MediatR;

namespace DocFlow.Application.Bandeja.Queries.GetDocumentoDetalle;

public record GetDocumentoDetalleQuery(Guid Id, Guid UsuarioId) : IRequest<DocumentoDetalleDto>;
