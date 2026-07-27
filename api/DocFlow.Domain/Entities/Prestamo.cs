using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Prestamo
{
    public Guid Id { get; private set; }
    public Guid ArchivadorId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public DateTime FechaPrestamo { get; private set; }
    public DateTime? FechaDevolucion { get; private set; }
    public string? Observacion { get; private set; }
    public EstadoPrestamo Estado { get; private set; }
    public DateTime CreadoEn { get; private set; }

    // Navigation
    public Archivador? Archivador { get; private set; }
    public Usuario? Usuario { get; private set; }

    private Prestamo() { }

    public static Prestamo Crear(
        Guid archivadorId,
        Guid usuarioId,
        string? observacion = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new Prestamo
        {
            Id = Guid.NewGuid(),
            ArchivadorId = archivadorId,
            UsuarioId = usuarioId,
            FechaPrestamo = now,
            Observacion = observacion,
            Estado = EstadoPrestamo.Activo,
            CreadoEn = now,
        };
    }

    public void Devolver()
    {
        if (Estado != EstadoPrestamo.Activo)
            throw new InvalidOperationException("El préstamo ya fue devuelto.");

        Estado = EstadoPrestamo.Devuelto;
        FechaDevolucion = DateTime.UtcNow;
    }
}
