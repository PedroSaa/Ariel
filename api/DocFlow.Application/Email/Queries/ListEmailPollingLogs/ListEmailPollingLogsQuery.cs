using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Queries.ListEmailPollingLogs;

/// <summary>
/// Returns a paginated list of polling logs with optional cuentaId filter.
/// </summary>
public record ListEmailPollingLogsQuery(
    Guid? CuentaId = null,
    int Pagina = 1,
    int TamanoPagina = 20
) : IRequest<PaginatedEmailResponse<EmailPollingLogDto>>;

public class ListEmailPollingLogsQueryValidator : AbstractValidator<ListEmailPollingLogsQuery>
{
    public ListEmailPollingLogsQueryValidator()
    {
        RuleFor(x => x.Pagina).GreaterThanOrEqualTo(1)
            .WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.TamanoPagina).InclusiveBetween(1, 100)
            .WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public class ListEmailPollingLogsHandler
    : IRequestHandler<ListEmailPollingLogsQuery, PaginatedEmailResponse<EmailPollingLogDto>>
{
    private readonly IEmailRepository _repo;

    public ListEmailPollingLogsHandler(IEmailRepository repo) => _repo = repo;

    public async Task<PaginatedEmailResponse<EmailPollingLogDto>> Handle(
        ListEmailPollingLogsQuery q,
        CancellationToken ct)
    {
        var (items, total) = await _repo.GetPollingLogsAsync(
            q.CuentaId, q.Pagina, q.TamanoPagina, ct);

        var dtos = items.Select(l => new EmailPollingLogDto(
            l.Id,
            l.CuentaId,
            l.IniciadoEn,
            l.FinalizadoEn,
            l.Recibidos,
            l.Procesados,
            l.Errores,
            l.ErrorMensaje
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedEmailResponse<EmailPollingLogDto>(dtos, total, q.Pagina, totalPaginas);
    }
}
