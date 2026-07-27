namespace DocFlow.Domain.Entities;

public class ConfiguracionSistema
{
    public Guid Id { get; private set; }
    public string Clave { get; private set; } = string.Empty;
    public string Valor { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    private ConfiguracionSistema() { }

    public static ConfiguracionSistema Crear(Guid id, string clave, string valor, string descripcion)
    {
        return new ConfiguracionSistema
        {
            Id = id,
            Clave = clave,
            Valor = valor,
            Descripcion = descripcion,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow
        };
    }

    public void Actualizar(string valor, string descripcion)
    {
        Valor = valor;
        Descripcion = descripcion;
        ActualizadoEn = DateTime.UtcNow;
    }
}
