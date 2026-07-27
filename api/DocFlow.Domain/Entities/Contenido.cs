namespace DocFlow.Domain.Entities;

public class Contenido
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public byte[] Bytes { get; private set; } = [];
    public string ContentType { get; private set; } = "application/pdf";
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public Documento Documento { get; private set; } = null!;

    private Contenido() { }

    public static Contenido Crear(Guid documentoId, byte[] bytes, string contentType = "application/pdf")
        => new()
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            Bytes = bytes,
            ContentType = contentType,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        };

    public void Actualizar(byte[] bytes, string contentType)
    {
        Bytes = bytes;
        ContentType = contentType;
        ActualizadoEn = DateTime.UtcNow;
    }
}
