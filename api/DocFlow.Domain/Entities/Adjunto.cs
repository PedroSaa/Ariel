namespace DocFlow.Domain.Entities;

public class Adjunto
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public string NombreArchivo { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public long Tamano { get; private set; }
    public DateTime CreadoEn { get; private set; }

    public byte[]? ContenidoBytes { get; private set; }

    public Documento Documento { get; private set; } = null!;

    private Adjunto() { }

    public static Adjunto Crear(Guid documentoId, string nombreArchivo, string url, long tamano, byte[]? contenidoBytes = null)
    {
        return new Adjunto
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            NombreArchivo = nombreArchivo,
            Url = url,
            Tamano = tamano,
            CreadoEn = DateTime.UtcNow,
            ContenidoBytes = contenidoBytes,
        };
    }
}
