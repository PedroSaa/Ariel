using System.Text.RegularExpressions;

namespace DocFlow.Application.Common;

public static partial class PasswordPolicyValidator
{
    // Min 8 chars, at least 1 uppercase, 1 lowercase, 1 digit, 1 special char
    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]).{8,}$")]
    private static partial Regex PasswordRegex();

    public static PasswordValidationResult Validate(string password)
        => Validate(password, minLength: 8, requireUpper: true, requireSpecial: true);

    public static PasswordValidationResult Validate(
        string password,
        int minLength,
        bool requireUpper,
        bool requireSpecial)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(password))
        {
            errors.Add("La contraseña no puede estar vacía.");
            return new PasswordValidationResult(false, errors);
        }

        if (password.Length < minLength)
            errors.Add($"La contraseña debe tener al menos {minLength} caracteres.");

        if (requireUpper && !password.Any(char.IsUpper))
            errors.Add("La contraseña debe incluir al menos una mayúscula.");

        if (!password.Any(char.IsLower))
            errors.Add("La contraseña debe contener al menos una minúscula.");

        if (!password.Any(char.IsDigit))
            errors.Add("La contraseña debe contener al menos un dígito.");

        if (requireSpecial && !password.Any(c => !char.IsLetterOrDigit(c)))
            errors.Add("La contraseña debe incluir al menos un carácter especial.");

        return new PasswordValidationResult(errors.Count == 0, errors);
    }
}

public record PasswordValidationResult(bool IsValid, IReadOnlyList<string> Errors);
