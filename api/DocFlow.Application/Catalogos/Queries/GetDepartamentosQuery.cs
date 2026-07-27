using DocFlow.Application.Catalogos.DTOs;
using MediatR;

namespace DocFlow.Application.Catalogos.Queries;

public record GetDepartamentosQuery : IRequest<IReadOnlyList<DepartamentoResumenDto>>;
