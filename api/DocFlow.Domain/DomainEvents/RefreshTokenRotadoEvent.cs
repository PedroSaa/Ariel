using MediatR;

namespace DocFlow.Domain.DomainEvents;

public record RefreshTokenRotadoEvent(Guid UsuarioId, bool TokenExpirado) : INotification;
