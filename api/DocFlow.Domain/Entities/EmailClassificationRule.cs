using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class EmailClassificationRule
{
    public Guid Id { get; private set; }
    public Guid CuentaId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public TipoReglaEmail Tipo { get; private set; }
    public string Valor { get; private set; } = string.Empty;
    public TipoFormato Formato { get; private set; }
    public Guid? DepartamentoDestinoId { get; private set; }
    public int Orden { get; private set; }
    public bool Activa { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public EmailCuenta? Cuenta { get; private set; }
    public Departamento? DepartamentoDestino { get; private set; }

    private EmailClassificationRule() { }

    public static EmailClassificationRule Crear(
        Guid id,
        Guid cuentaId,
        string nombre,
        TipoReglaEmail tipo,
        string valor,
        TipoFormato formato,
        int orden,
        Guid? departamentoDestinoId = null)
    {
        if (cuentaId == Guid.Empty)
            throw new ArgumentException("La cuenta de la regla email es obligatoria.", nameof(cuentaId));

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la regla email es obligatorio.", nameof(nombre));

        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El valor de la regla email es obligatorio.", nameof(valor));

        if (orden < 0)
            throw new ArgumentOutOfRangeException(nameof(orden), "El orden no puede ser negativo.");

        var now = DateTime.UtcNow;

        return new EmailClassificationRule
        {
            Id = id,
            CuentaId = cuentaId,
            Nombre = nombre,
            Tipo = tipo,
            Valor = valor,
            Formato = formato,
            DepartamentoDestinoId = departamentoDestinoId,
            Orden = orden,
            Activa = true,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void Activar()
    {
        if (Activa)
            return;

        Activa = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        if (!Activa)
            return;

        Activa = false;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Reordenar(int orden)
    {
        if (orden < 0)
            throw new ArgumentOutOfRangeException(nameof(orden), "El orden no puede ser negativo.");

        Orden = orden;
        ActualizadoEn = DateTime.UtcNow;
    }
}
