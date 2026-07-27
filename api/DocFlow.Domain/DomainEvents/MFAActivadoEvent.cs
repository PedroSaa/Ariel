using MediatR;

namespace DocFlow.Domain.DomainEvents;

public record MFAActivadoEvent(Guid UsuarioId, string Accion) : INotification;
