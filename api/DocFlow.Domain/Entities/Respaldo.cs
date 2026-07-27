using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Respaldo
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public DateTime FechaCreacion { get; private set; }
    public long TamanioBytes { get; private set; }
    public EstadoRespaldo Estado { get; private set; }
    public string Ruta { get; private set; } = string.Empty;

    private Respaldo() { }

    public static Respaldo Crear(Guid id, string nombre, string ruta)
    {
        return new Respaldo
        {
            Id = id,
            Nombre = nombre,
            FechaCreacion = DateTime.UtcNow,
            TamanioBytes = 0,
            Estado = EstadoRespaldo.Pendiente,
            Ruta = ruta
        };
    }

    public void MarcarEnProceso()
    {
        Estado = EstadoRespaldo.EnProceso;
    }

    public void Completar(string ruta, long tamanioBytes)
    {
        Ruta = ruta;
        TamanioBytes = tamanioBytes;
        Estado = EstadoRespaldo.Completado;
    }

    public void Fallar()
    {
        Estado = EstadoRespaldo.Fallido;
    }
}
