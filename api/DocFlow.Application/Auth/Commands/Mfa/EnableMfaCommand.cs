using DocFlow.Application.Auth.DTOs;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Auth.Commands.Mfa;

public record EnableMfaCommand() : IRequest<EnableMfaResult>;

public class EnableMfaCommandValidator : AbstractValidator<EnableMfaCommand>
{
    // Validation is handled by the handler — user must be authenticated
}

public class EnableMfaCommandHandler : IRequestHandler<EnableMfaCommand, EnableMfaResult>
{
    private readonly ISeUsuariRepository _usuarioRepository;
    private readonly ITotpService _totpService;
    private readonly ICurrentUser _currentUser;

    public EnableMfaCommandHandler(
        ISeUsuariRepository usuarioRepository,
        ITotpService totpService,
        ICurrentUser currentUser)
    {
        _usuarioRepository = usuarioRepository;
        _totpService = totpService;
        _currentUser = currentUser;
    }

    public async Task<EnableMfaResult> Handle(EnableMfaCommand command, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new UnauthorizedAccessException();

        var usuario = await _usuarioRepository.GetByIdAsync(_currentUser.UserId.Value, ct)
            ?? throw new UnauthorizedAccessException();

        var secret = _totpService.GenerateSecret();
        usuario.EstablecerMfa(secret);
        await _usuarioRepository.UpdateAsync(usuario, ct);

        var provisioningUri = _totpService.GenerateProvisioningUri(secret, usuario.Personal?.Correo ?? string.Empty);

        return new EnableMfaResult(provisioningUri, secret);
    }
}
