namespace DocFlow.Domain.ValueObjects;

/// <summary>
/// Chilean RUT (Rol Único Tributario) value object with modulo-11 validation.
/// An invalid RUT cannot exist in memory — validation happens at construction time.
/// </summary>
public sealed record Rut
{
    public int Numero { get; }
    public string DigitoVerificador { get; }

    /// <summary>
    /// Formatted display: "12345678-5" or "60803000-K".
    /// </summary>
    public string Formatted => $"{Numero}-{DigitoVerificador}";

    private Rut(int numero, string digitoVerificador)
    {
        Numero = numero;
        DigitoVerificador = digitoVerificador;
    }

    /// <summary>
    /// Validates a raw Chilean RUT string via modulo-11 and creates the value object.
    /// Normalizes input: strips dots, hyphens, spaces; uppercases K.
    /// </summary>
    /// <param name="raw">Raw RUT string, e.g. "12.345.678-5" or "60803000-K".</param>
    /// <returns>A validated <see cref="Rut"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when the RUT is invalid or cannot be parsed.</exception>
    public static Rut Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("El RUT no puede ser vacío o contener solo espacios.", nameof(raw));

        // Normalize: strip dots, hyphens, spaces; uppercase
        var normalized = raw
            .Replace(".", "")
            .Replace("-", "")
            .Replace(" ", "")
            .ToUpperInvariant();

        if (normalized.Length < 2)
            throw new ArgumentException("El RUT debe tener al menos 2 caracteres (número + dígito verificador).", nameof(raw));

        // The last character is the verifier digit
        var digitoVerificador = normalized[^1].ToString();
        var numeroString = normalized[..^1];

        if (!int.TryParse(numeroString, out var numero) || numero <= 0)
            throw new ArgumentException("El cuerpo del RUT debe ser un número entero positivo.", nameof(raw));

        // Validate verifier character: must be 0-9 or K
        if (digitoVerificador != "K" && !int.TryParse(digitoVerificador, out _))
            throw new ArgumentException($"El dígito verificador '{digitoVerificador}' no es válido. Debe ser 0-9 o K.", nameof(raw));

        // Modulo-11 validation
        var expectedVerifier = ComputeModulo11(numero);
        if (digitoVerificador != expectedVerifier)
            throw new ArgumentException(
                $"El RUT '{raw}' no es válido. El dígito verificador esperado para {numero} es '{expectedVerifier}', pero se recibió '{digitoVerificador}'.",
                nameof(raw));

        return new Rut(numero, digitoVerificador);
    }

    /// <summary>
    /// Computes the modulo-11 verifier digit for a Chilean RUT number.
    /// </summary>
    /// <returns>"0"–"9" or "K" (when the computed value is 10).</returns>
    private static string ComputeModulo11(int numero)
    {
        var digits = numero.ToString();
        var sum = 0;
        var multiplier = 2;

        // Process digits from right to left
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var digit = digits[i] - '0';
            sum += digit * multiplier;

            multiplier++;
            if (multiplier > 7)
                multiplier = 2;
        }

        var remainder = sum % 11;
        var verifier = 11 - remainder;

        return verifier switch
        {
            11 => "0",
            10 => "K",
            _ => verifier.ToString()
        };
    }
}
