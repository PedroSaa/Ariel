using DocFlow.Application.Archivadores.DTOs;
using MediatR;

namespace DocFlow.Application.Archivadores.Queries.GetArchivador;

public record GetArchivadorQuery(Guid Id) : IRequest<ArchiverDetalleDto>;
