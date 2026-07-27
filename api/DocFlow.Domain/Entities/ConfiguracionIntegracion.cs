using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class ConfiguracionIntegracion
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public TipoIntegracion Tipo { get; private set; }
    public string BaseUrl { get; private set; } = string.Empty;
    public string ApiKey { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    private ConfiguracionIntegracion() { }

    public static ConfiguracionIntegracion Crear(Guid id, string nombre, TipoIntegracion tipo, string baseUrl, string apiKey, bool activo = true)
    {
        return new ConfiguracionIntegracion
        {
            Id = id,
            Nombre = nombre,
            Tipo = tipo,
            BaseUrl = baseUrl,
            ApiKey = apiKey,
            Activo = activo,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow
        };
    }

    public void Actualizar(string nombre, string baseUrl, string apiKey, bool activo)
    {
        Nombre = nombre;
        BaseUrl = baseUrl;
        ApiKey = apiKey;
        Activo = activo;
        ActualizadoEn = DateTime.UtcNow;
    }
}
