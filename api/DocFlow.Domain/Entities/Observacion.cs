namespace DocFlow.Domain.Entities;

public class Observacion
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Texto { get; private set; } = string.Empty;
    public DateTime CreadoEn { get; private set; }

    public Documento Documento { get; private set; } = null!;

    private Observacion() { }

    public static Observacion Crear(Guid documentoId, Guid usuarioId, string texto)
    {
        return new Observacion
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            UsuarioId = usuarioId,
            Texto = texto,
            CreadoEn = DateTime.UtcNow,
        };
    }
}
