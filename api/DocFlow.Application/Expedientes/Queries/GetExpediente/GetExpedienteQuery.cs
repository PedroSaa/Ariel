using DocFlow.Application.Expedientes.DTOs;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpediente;

public record GetExpedienteQuery(Guid Id) : IRequest<ExpedienteDetalleDto>;
