using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Commands.TestEmailCuentaConnection;

/// <summary>
/// Tests the connection to an email account.
/// </summary>
public record TestEmailCuentaConnectionCommand(Guid CuentaId) : IRequest<EmailConnectionResult>;

public class TestEmailCuentaConnectionValidator : AbstractValidator<TestEmailCuentaConnectionCommand>
{
    public TestEmailCuentaConnectionValidator()
    {
        RuleFor(x => x.CuentaId).NotEmpty()
            .WithMessage("El Id de la cuenta email es obligatorio.");
    }
}

public class TestEmailCuentaConnectionHandler
    : IRequestHandler<TestEmailCuentaConnectionCommand, EmailConnectionResult>
{
    private readonly IEmailRepository _repo;
    private readonly IEmailClientService _client;

    public TestEmailCuentaConnectionHandler(IEmailRepository repo, IEmailClientService client)
    {
        _repo = repo;
        _client = client;
    }

    public async Task<EmailConnectionResult> Handle(
        TestEmailCuentaConnectionCommand cmd,
        CancellationToken ct)
    {
        var cuenta = await _repo.GetCuentaByIdAsync(cmd.CuentaId, ct)
            ?? throw new KeyNotFoundException($"Cuenta de email {cmd.CuentaId} no encontrada.");

        return await _client.TestConnectionAsync(cuenta, ct);
    }
}
