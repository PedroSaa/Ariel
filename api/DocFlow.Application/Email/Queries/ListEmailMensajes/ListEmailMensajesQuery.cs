using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Queries.ListEmailMensajes;

/// <summary>
/// Returns a paginated list of email messages with optional filters.
/// </summary>
public record ListEmailMensajesQuery(
    Guid? CuentaId = null,
    EstadoEmailMensaje? Estado = null,
    int Pagina = 1,
    int TamanoPagina = 20
) : IRequest<PaginatedEmailResponse<EmailMensajeDto>>;

public class ListEmailMensajesQueryValidator : AbstractValidator<ListEmailMensajesQuery>
{
    public ListEmailMensajesQueryValidator()
    {
        RuleFor(x => x.Pagina).GreaterThanOrEqualTo(1)
            .WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.TamanoPagina).InclusiveBetween(1, 100)
            .WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class ListEmailMensajesHandler
    : IRequestHandler<ListEmailMensajesQuery, PaginatedEmailResponse<EmailMensajeDto>>
{
    private readonly IEmailRepository _repo;

    public ListEmailMensajesHandler(IEmailRepository repo) => _repo = repo;

    public async Task<PaginatedEmailResponse<EmailMensajeDto>> Handle(
        ListEmailMensajesQuery q,
        CancellationToken ct)
    {
        var (items, total) = await _repo.GetMensajesAsync(
            q.CuentaId, q.Estado, q.Pagina, q.TamanoPagina, ct);

        var dtos = items.Select(m => new EmailMensajeDto(
            m.Id,
            m.CuentaId,
            m.MessageId,
            m.Remitente,
            m.Asunto,
            m.BodyPreview,
            m.RecibidoEn,
            m.TieneAdjuntos,
            m.Estado,
            m.FormatoClasificado,
            m.DepartamentoDestinoId,
            m.DocumentoId,
            m.ErrorMensaje,
            m.CreadoEn
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedEmailResponse<EmailMensajeDto>(dtos, total, q.Pagina, totalPaginas);
    }
}
