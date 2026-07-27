using DocFlow.Domain.ValueObjects.RRHH;

namespace DocFlow.Domain.Entities.RRHH;

public class Jornada
{
    public const int NombreMaxLength = 120;
    public const int DescripcionMaxLength = 500;

    private readonly List<JornadaBloque> _bloques = [];

    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public bool Activa { get; private set; }
    public int ToleranciaAtrasoMinutos { get; private set; }
    public Guid CreadoPor { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public IReadOnlyCollection<JornadaBloque> Bloques => _bloques.AsReadOnly();

    // Required by EF Core
    private Jornada() { }

    /// <summary>
    /// Factory method. Creates a new active Jornada with no bloques.
    /// </summary>
    public static Jornada Crear(
        Guid id,
        string nombre,
        Guid creadoPor,
        string? descripcion = null,
        int toleranciaAtrasoMinutos = 0,
        DateTime? referenciaTemporal = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador de la jornada es obligatorio.", nameof(id));

        ValidateNombre(nombre);

        if (creadoPor == Guid.Empty)
            throw new ArgumentException("El usuario que crea la jornada es obligatorio.", nameof(creadoPor));

        if (toleranciaAtrasoMinutos < 0)
            throw new ArgumentException("La tolerancia de atraso no puede ser negativa.", nameof(toleranciaAtrasoMinutos));

        var now = referenciaTemporal ?? DateTime.UtcNow;
        return new Jornada
        {
            Id = id,
            Nombre = nombre.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim(),
            Activa = true,
            ToleranciaAtrasoMinutos = toleranciaAtrasoMinutos,
            CreadoPor = creadoPor,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    /// <summary>
    /// Updates nombre, descripcion, and tolerancia. Does not touch bloques.
    /// </summary>
    public void Actualizar(string nombre, string? descripcion, int toleranciaAtrasoMinutos)
    {
        ValidateNombre(nombre);

        if (toleranciaAtrasoMinutos < 0)
            throw new ArgumentException("La tolerancia de atraso no puede ser negativa.", nameof(toleranciaAtrasoMinutos));

        Nombre = nombre.Trim();
        Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
        ToleranciaAtrasoMinutos = toleranciaAtrasoMinutos;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Activar()
    {
        Activa = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        Activa = false;
        ActualizadoEn = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a single bloque. Rejects duplicate DiaSemana.
    /// </summary>
    public void AgregarBloque(JornadaBloque bloque)
    {
        ArgumentNullException.ThrowIfNull(bloque);
        EnsureNoDuplicateDia(bloque.DiaSemana, _bloques);
        _bloques.Add(bloque);
        ActualizadoEn = DateTime.UtcNow;
    }

    /// <summary>
    /// Replaces all bloques atomically. Validates no duplicates within the new set.
    /// </summary>
    public void ReemplazarBloques(IEnumerable<JornadaBloque> bloques)
    {
        ArgumentNullException.ThrowIfNull(bloques);
        var lista = bloques.ToList();

        var duplicates = lista
            .GroupBy(b => b.DiaSemana)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Count > 0)
            throw new InvalidOperationException(
                $"Los bloques contienen días duplicados: {string.Join(", ", duplicates)}.");

        _bloques.Clear();
        _bloques.AddRange(lista);
        ActualizadoEn = DateTime.UtcNow;
    }

    /// <summary>
    /// Returns the total theoretical weekly work hours across all bloques.
    /// </summary>
    public double HorasSemanalesTeoricas()
        => _bloques.Sum(b => b.MinutosLaborales) / 60.0;

    // ── Private helpers ──────────────────────────────────────────────────────

    private static void ValidateNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la jornada es obligatorio.", nameof(nombre));

        if (nombre.Trim().Length > NombreMaxLength)
            throw new ArgumentException(
                $"El nombre de la jornada no puede superar {NombreMaxLength} caracteres.", nameof(nombre));
    }

    private static void EnsureNoDuplicateDia(
        Enums.RRHH.DiaSemana dia,
        IEnumerable<JornadaBloque> existentes)
    {
        if (existentes.Any(b => b.DiaSemana == dia))
            throw new InvalidOperationException(
                $"Ya existe un bloque para el día {dia}. Solo se permite un bloque por día.");
    }
}
