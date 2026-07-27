using DocFlow.Application.Expedientes.DTOs;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteHistorial;

public record GetExpedienteHistorialQuery(Guid ExpedienteId) : IRequest<IReadOnlyList<CambioCampoDto>>;
