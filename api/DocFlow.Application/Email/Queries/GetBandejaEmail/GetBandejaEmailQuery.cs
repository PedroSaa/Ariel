using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Queries.GetBandejaEmail;

/// <summary>
/// Lists unread messages from the email server for a given account.
/// </summary>
public record GetBandejaEmailQuery(Guid CuentaId) : IRequest<IReadOnlyList<EmailInboxItemDto>>;

public class GetBandejaEmailQueryValidator : AbstractValidator<GetBandejaEmailQuery>
{
    public GetBandejaEmailQueryValidator()
    {
        RuleFor(x => x.CuentaId).NotEmpty()
            .WithMessage("El Id de la cuenta email es obligatorio.");
    }
}

public class GetBandejaEmailHandler
    : IRequestHandler<GetBandejaEmailQuery, IReadOnlyList<EmailInboxItemDto>>
{
    private readonly IEmailRepository _repo;
    private readonly IEmailClientService _client;

    public GetBandejaEmailHandler(IEmailRepository repo, IEmailClientService client)
    {
        _repo = repo;
        _client = client;
    }

    public async Task<IReadOnlyList<EmailInboxItemDto>> Handle(
        GetBandejaEmailQuery query,
        CancellationToken ct)
    {
        var cuenta = await _repo.GetCuentaByIdAsync(query.CuentaId, ct)
            ?? throw new KeyNotFoundException($"Cuenta de email {query.CuentaId} no encontrada.");

        if (!cuenta.PuedeImportar())
            throw new InvalidOperationException(
                $"La cuenta de email '{cuenta.Nombre}' no está activa o no puede importar mensajes.");

        var items = await _client.GetUnreadAsync(cuenta, ct);

        return items.Select(i => new EmailInboxItemDto(
            i.MessageId,
            i.From,
            i.Subject,
            i.BodyPreview,
            i.ReceivedAt,
            i.HasAttachments)).ToList();
    }
}
