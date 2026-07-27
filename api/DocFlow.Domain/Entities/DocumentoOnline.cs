using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class DocumentoOnline
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public string PlantillaRuta { get; private set; } = string.Empty;
    public EstadoDocumentoOnline ContenidoEstado { get; private set; }
    public int VersionActual { get; private set; }
    public Guid? EditadoPorId { get; private set; }
    public DateTime? FechaEdicion { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    // Navegación
    public Documento Documento { get; private set; } = null!;
    public Usuario? EditadoPor { get; private set; }
    public ICollection<VersionDocumentoOnline> Versiones { get; private set; } = [];

    private DocumentoOnline() { }

    public static DocumentoOnline Crear(
        Guid id,
        Guid documentoId,
        string plantillaRuta)
    {
        return new DocumentoOnline
        {
            Id = id,
            DocumentoId = documentoId,
            PlantillaRuta = plantillaRuta,
            ContenidoEstado = EstadoDocumentoOnline.Borrador,
            VersionActual = 0,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        };
    }

    public void RegistrarGuardado(Guid editadoPorId)
    {
        if (ContenidoEstado == EstadoDocumentoOnline.Firmado)
            throw new InvalidOperationException("No se puede guardar un documento online en estado Firmado.");

        ContenidoEstado = EstadoDocumentoOnline.Guardado;
        VersionActual++;
        EditadoPorId = editadoPorId;
        FechaEdicion = DateTime.UtcNow;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Firmar(Guid editadoPorId)
    {
        if (ContenidoEstado != EstadoDocumentoOnline.Guardado)
            throw new InvalidOperationException("Solo se puede firmar un documento online en estado Guardado.");

        ContenidoEstado = EstadoDocumentoOnline.Firmado;
        EditadoPorId = editadoPorId;
        FechaEdicion = DateTime.UtcNow;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Restaurar()
    {
        if (ContenidoEstado == EstadoDocumentoOnline.Borrador)
            throw new InvalidOperationException("No se puede restaurar un documento online que ya está en estado Borrador.");

        ContenidoEstado = EstadoDocumentoOnline.Borrador;
        ActualizadoEn = DateTime.UtcNow;
    }
}
