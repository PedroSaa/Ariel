using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Email.Queries.GetEmailCuenta;

/// <summary>
/// Returns a single email account by id.
/// </summary>
public record GetEmailCuentaQuery(Guid CuentaId) : IRequest<EmailCuentaDto>;

public class GetEmailCuentaHandler : IRequestHandler<GetEmailCuentaQuery, EmailCuentaDto>
{
    private readonly IEmailRepository _repo;

    public GetEmailCuentaHandler(IEmailRepository repo) => _repo = repo;

    public async Task<EmailCuentaDto> Handle(
        GetEmailCuentaQuery query,
        CancellationToken ct)
    {
        var cuenta = await _repo.GetCuentaByIdAsync(query.CuentaId, ct)
            ?? throw new KeyNotFoundException($"Cuenta de email {query.CuentaId} no encontrada.");

        return new EmailCuentaDto(
            cuenta.Id,
            cuenta.Nombre,
            cuenta.Protocolo,
            cuenta.Host,
            cuenta.Puerto,
            cuenta.UsarSsl,
            cuenta.Usuario,
            cuenta.Estado,
            cuenta.CreadoEn,
            cuenta.ActualizadoEn);
    }
}
