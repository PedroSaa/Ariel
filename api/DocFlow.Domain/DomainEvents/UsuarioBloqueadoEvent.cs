using MediatR;

namespace DocFlow.Domain.DomainEvents;

public record UsuarioBloqueadoEvent(Guid UsuarioId, int DuracionMinutos, int IntentosFallidos, string Origen) : INotification;
