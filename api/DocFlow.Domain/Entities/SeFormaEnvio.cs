namespace DocFlow.Domain.Entities;

public class SeFormaEnvio
{
    public short IdFormaEnvio { get; private set; }
    public string FormaEnvio { get; private set; } = string.Empty;

    private SeFormaEnvio() { }

    public SeFormaEnvio(short idFormaEnvio, string formaEnvio)
    {
        if (idFormaEnvio <= 0)
            throw new ArgumentOutOfRangeException(nameof(idFormaEnvio), "El identificador de forma de envío es obligatorio.");

        if (string.IsNullOrWhiteSpace(formaEnvio))
            throw new ArgumentException("La forma de envío es obligatoria.", nameof(formaEnvio));

        IdFormaEnvio = idFormaEnvio;
        FormaEnvio = formaEnvio.Trim();
    }

    public void Actualizar(string formaEnvio)
    {
        if (string.IsNullOrWhiteSpace(formaEnvio))
            throw new ArgumentException("La forma de envío es obligatoria.", nameof(formaEnvio));

        FormaEnvio = formaEnvio.Trim();
    }
}
