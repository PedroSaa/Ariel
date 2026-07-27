using DocFlow.Application.Expedientes.DTOs;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteBitacora;

public record GetExpedienteBitacoraQuery(
    Guid ExpedienteId,
    DateTime? Desde = null,
    DateTime? Hasta = null,
    int Pagina = 1,
    int TamanoPagina = 20
) : IRequest<PaginatedBitacoraResponse>;
