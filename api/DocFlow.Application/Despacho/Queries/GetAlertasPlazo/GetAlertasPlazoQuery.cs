using DocFlow.Application.Despacho.DTOs;
using MediatR;

namespace DocFlow.Application.Despacho.Queries.GetAlertasPlazo;

public record GetAlertasPlazoQuery : IRequest<IReadOnlyList<AlertaPlazoDto>>;
