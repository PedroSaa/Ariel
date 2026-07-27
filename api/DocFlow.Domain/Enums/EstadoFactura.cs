namespace DocFlow.Domain.Enums;

public enum EstadoFactura
{
    Recibido,
    Pendiente,
    Revision,
    Validada,
    Aprobada,
    Aprobado = Aprobada,
    Rechazada,
    Rechazado = Rechazada,
    Pagada,
    Pagado = Pagada
}
