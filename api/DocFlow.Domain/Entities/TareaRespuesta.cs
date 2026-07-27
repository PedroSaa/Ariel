namespace DocFlow.Domain.Entities;

public class TareaRespuesta
{
    public Guid Id { get; private set; }
    public Guid TareaId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Texto { get; private set; } = string.Empty;
    public bool Completa { get; private set; }
    public DateTime CreadoEn { get; private set; }

    public Tarea Tarea { get; private set; } = null!;
    public Usuario? Usuario { get; private set; }

    private TareaRespuesta() { }

    public static TareaRespuesta Crear(Guid tareaId, Guid usuarioId, string texto, bool completa, DateTime? creadoEn = null)
    {
        return new TareaRespuesta
        {
            Id = Guid.NewGuid(),
            TareaId = tareaId,
            UsuarioId = usuarioId,
            Texto = texto,
            Completa = completa,
            CreadoEn = creadoEn ?? DateTime.UtcNow,
        };
    }
}
