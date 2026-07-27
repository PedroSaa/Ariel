namespace DocFlow.Application.Integraciones;

public interface IClaveUnicaService
{
    bool IsConfigured { get; }
    ClaveUnicaStartResult CreateStart(string? returnUrl);
    ClaveUnicaCallbackResult CompleteCallback(string? code, string? state);
    Task<ClaveUnicaUserResult?> ExchangeCodeAsync(string code);
}

public sealed class ClaveUnicaStartResult
{
    public bool Success { get; }
    public string Message { get; }
    public string? RedirectUrl { get; }

    public ClaveUnicaStartResult(bool success, string message, string? redirectUrl = null)
    {
        Success = success;
        Message = message;
        RedirectUrl = redirectUrl;
    }
}

public sealed class ClaveUnicaCallbackResult
{
    public bool Success { get; }
    public string Message { get; }
    public string? ReturnUrl { get; }

    public ClaveUnicaCallbackResult(bool success, string message, string? returnUrl = null)
    {
        Success = success;
        Message = message;
        ReturnUrl = returnUrl;
    }
}

public record ClaveUnicaUserResult(string Rut, string Nombre, string? Email, string? Sub = null);
