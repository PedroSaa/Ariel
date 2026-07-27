using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Email.Queries.ListEmailCuentas;

/// <summary>
/// Returns a list of email accounts, optionally including inactive ones.
/// </summary>
public record ListEmailCuentasQuery(bool? IncluirInactivas = null)
    : IRequest<IReadOnlyList<EmailCuentaListItemDto>>;

public class ListEmailCuentasHandler : IRequestHandler<ListEmailCuentasQuery, IReadOnlyList<EmailCuentaListItemDto>>
{
    private readonly IEmailRepository _repo;

    public ListEmailCuentasHandler(IEmailRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<EmailCuentaListItemDto>> Handle(
        ListEmailCuentasQuery query,
        CancellationToken ct)
    {
        var cuentas = await _repo.GetCuentasAsync(
            incluirInactivas: query.IncluirInactivas ?? false,
            cancellationToken: ct);

        return cuentas.Select(c => new EmailCuentaListItemDto(
            c.Id,
            c.Nombre,
            c.Protocolo,
            c.Host,
            c.Usuario,
            c.Estado)).ToList();
    }
}
