using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class EmailMensaje
{
    public Guid Id { get; private set; }
    public Guid CuentaId { get; private set; }
    public string MessageId { get; private set; } = string.Empty;
    public string Remitente { get; private set; } = string.Empty;
    public string Asunto { get; private set; } = string.Empty;
    public string BodyPreview { get; private set; } = string.Empty;
    public DateTime RecibidoEn { get; private set; }
    public bool TieneAdjuntos { get; private set; }
    public EstadoEmailMensaje Estado { get; private set; }
    public TipoFormato? FormatoClasificado { get; private set; }
    public Guid? DepartamentoDestinoId { get; private set; }
    public Guid? DocumentoId { get; private set; }
    public string? ErrorMensaje { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public EmailCuenta? Cuenta { get; private set; }
    public Documento? Documento { get; private set; }
    public Departamento? DepartamentoDestino { get; private set; }

    private EmailMensaje() { }

    public static EmailMensaje Crear(
        Guid id,
        Guid cuentaId,
        string messageId,
        string remitente,
        string asunto,
        string bodyPreview,
        DateTime recibidoEn,
        bool tieneAdjuntos)
    {
        if (cuentaId == Guid.Empty)
            throw new ArgumentException("La cuenta del mensaje email es obligatoria.", nameof(cuentaId));

        if (string.IsNullOrWhiteSpace(messageId))
            throw new ArgumentException("El messageId del email es obligatorio.", nameof(messageId));

        if (string.IsNullOrWhiteSpace(remitente))
            throw new ArgumentException("El remitente del email es obligatorio.", nameof(remitente));

        var now = DateTime.UtcNow;

        return new EmailMensaje
        {
            Id = id,
            CuentaId = cuentaId,
            MessageId = messageId,
            Remitente = remitente,
            Asunto = asunto,
            BodyPreview = bodyPreview,
            RecibidoEn = recibidoEn,
            TieneAdjuntos = tieneAdjuntos,
            Estado = EstadoEmailMensaje.Pendiente,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public bool TieneMismaIdentidad(Guid cuentaId, string messageId) =>
        CuentaId == cuentaId && string.Equals(MessageId, messageId, StringComparison.OrdinalIgnoreCase);

    public void Clasificar(TipoFormato formato, Guid? departamentoDestinoId = null)
    {
        FormatoClasificado = formato;
        DepartamentoDestinoId = departamentoDestinoId;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void MarcarProcesado(Guid documentoId)
    {
        if (Estado == EstadoEmailMensaje.Procesado)
            return;

        if (documentoId == Guid.Empty)
            throw new ArgumentException("El documento generado es obligatorio.", nameof(documentoId));

        if (Estado == EstadoEmailMensaje.Error)
            throw new InvalidOperationException("No se puede procesar un mensaje email en estado Error.");

        DocumentoId = documentoId;
        Estado = EstadoEmailMensaje.Procesado;
        ErrorMensaje = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void MarcarError(string errorMensaje)
    {
        if (string.IsNullOrWhiteSpace(errorMensaje))
            throw new ArgumentException("El mensaje de error es obligatorio.", nameof(errorMensaje));

        Estado = EstadoEmailMensaje.Error;
        ErrorMensaje = errorMensaje;
        ActualizadoEn = DateTime.UtcNow;
    }
}
