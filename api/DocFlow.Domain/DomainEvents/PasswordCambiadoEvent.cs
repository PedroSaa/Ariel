using MediatR;

namespace DocFlow.Domain.DomainEvents;

public record PasswordCambiadoEvent(
    Guid UsuarioId,
    string IniciadoPor,   // "usuario" | "admin"
    Guid? AdminId         // null when user self-changes
) : INotification;
