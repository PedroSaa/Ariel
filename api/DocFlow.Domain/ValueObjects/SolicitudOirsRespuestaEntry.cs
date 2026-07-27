namespace DocFlow.Domain.ValueObjects;

public class SolicitudOirsRespuestaEntry
{
    public Guid Id { get; private set; }
    public string TextoRespuesta { get; private set; } = string.Empty;
    public string? ReferenciaDocumento { get; private set; }
    public Guid UsuarioId { get; private set; }
    public DateTime RegistradaEn { get; private set; }

    private SolicitudOirsRespuestaEntry() { }

    internal static SolicitudOirsRespuestaEntry Crear(
        string textoRespuesta,
        string? referenciaDocumento,
        Guid usuarioId,
        DateTime registradaEn)
        => new()
        {
            Id = Guid.NewGuid(),
            TextoRespuesta = textoRespuesta,
            ReferenciaDocumento = referenciaDocumento,
            UsuarioId = usuarioId,
            RegistradaEn = registradaEn,
        };
}
