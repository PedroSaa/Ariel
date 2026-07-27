using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class EmailCuenta
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public ProtocoloEmail Protocolo { get; private set; }
    public string Host { get; private set; } = string.Empty;
    public int Puerto { get; private set; }
    public bool UsarSsl { get; private set; }
    public string Usuario { get; private set; } = string.Empty;
    public string CredencialProtegida { get; private set; } = string.Empty;
    public EstadoEmailCuenta Estado { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public ICollection<EmailMensaje> Mensajes { get; private set; } = [];
    public ICollection<EmailClassificationRule> Reglas { get; private set; } = [];
    public ICollection<EmailPollingLog> PollingLogs { get; private set; } = [];

    private EmailCuenta() { }

    public static EmailCuenta Crear(
        Guid id,
        string nombre,
        ProtocoloEmail protocolo,
        string host,
        int puerto,
        bool usarSsl,
        string usuario,
        string credencialProtegida)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la cuenta email es obligatorio.", nameof(nombre));

        if (string.IsNullOrWhiteSpace(host))
            throw new ArgumentException("El host de la cuenta email es obligatorio.", nameof(host));

        if (puerto <= 0)
            throw new ArgumentOutOfRangeException(nameof(puerto), "El puerto debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(usuario))
            throw new ArgumentException("El usuario de la cuenta email es obligatorio.", nameof(usuario));

        if (string.IsNullOrWhiteSpace(credencialProtegida))
            throw new ArgumentException("La credencial protegida es obligatoria.", nameof(credencialProtegida));

        var now = DateTime.UtcNow;

        return new EmailCuenta
        {
            Id = id,
            Nombre = nombre,
            Protocolo = protocolo,
            Host = host,
            Puerto = puerto,
            UsarSsl = usarSsl,
            Usuario = usuario,
            CredencialProtegida = credencialProtegida,
            Estado = EstadoEmailCuenta.Activa,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void Activar()
    {
        if (Estado == EstadoEmailCuenta.Activa)
            return;

        Estado = EstadoEmailCuenta.Activa;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        if (Estado == EstadoEmailCuenta.Inactiva)
            return;

        Estado = EstadoEmailCuenta.Inactiva;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void MarcarError()
    {
        if (Estado == EstadoEmailCuenta.Error)
            return;

        Estado = EstadoEmailCuenta.Error;
        ActualizadoEn = DateTime.UtcNow;
    }

    public bool PuedeImportar() => Estado == EstadoEmailCuenta.Activa;
}
