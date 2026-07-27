namespace DocFlow.Domain.Entities;

public class Referencia
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public Guid DocumentoReferenciadoId { get; private set; }
    public DateTime CreadoEn { get; private set; }

    public Documento Documento { get; private set; } = null!;

    private Referencia() { }

    public static Referencia Crear(Guid documentoId, Guid documentoReferenciadoId)
    {
        return new Referencia
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            DocumentoReferenciadoId = documentoReferenciadoId,
            CreadoEn = DateTime.UtcNow,
        };
    }
}
