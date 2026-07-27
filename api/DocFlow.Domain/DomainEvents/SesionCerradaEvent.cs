using MediatR;

namespace DocFlow.Domain.DomainEvents;

public record SesionCerradaEvent(Guid UsuarioId, string Ip) : INotification;
