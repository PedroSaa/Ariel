namespace DocFlow.Domain.Entities;

public class VersionDocumentoOnline
{
    public Guid Id { get; private set; }
    public Guid DocumentoOnlineId { get; private set; }
    public int VersionNumero { get; private set; }
    public string ContenidoRuta { get; private set; } = string.Empty;
    public long TamanoBytes { get; private set; }
    public Guid CreadoPorId { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    // Navegación
    public DocumentoOnline DocumentoOnline { get; private set; } = null!;
    public Usuario CreadoPor { get; private set; } = null!;

    private VersionDocumentoOnline() { }

    public static VersionDocumentoOnline Crear(
        Guid documentoOnlineId,
        int versionNumero,
        string contenidoRuta,
        long tamanoBytes,
        Guid creadoPorId)
    {
        return new VersionDocumentoOnline
        {
            Id = Guid.NewGuid(),
            DocumentoOnlineId = documentoOnlineId,
            VersionNumero = versionNumero,
            ContenidoRuta = contenidoRuta,
            TamanoBytes = tamanoBytes,
            CreadoPorId = creadoPorId,
            FechaCreacion = DateTime.UtcNow,
        };
    }
}
