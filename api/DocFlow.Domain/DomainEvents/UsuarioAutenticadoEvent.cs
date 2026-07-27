using MediatR;

namespace DocFlow.Domain.DomainEvents;

public record UsuarioAutenticadoEvent(Guid UsuarioId, string Ip, string Metodo) : INotification;
