using DocFlow.Application.Expedientes.DTOs;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteTree;

public record GetExpedienteTreeQuery(Guid ExpedienteId) : IRequest<IReadOnlyList<TreeNodeDto>>;
