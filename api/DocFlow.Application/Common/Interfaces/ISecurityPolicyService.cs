namespace DocFlow.Application.Common.Interfaces;

/// <summary>
/// Runtime reader for security policy values stored in ConfiguracionSistema.
/// Cache-aside via IMemoryCache with hardcoded fallback defaults.
/// All values are admin-editable at runtime without redeploy.
/// </summary>
public interface ISecurityPolicyService
{
    int GetLockoutMaxAttempts();
    int GetLockoutDurationMinutes();
    int GetJwtExpirationMinutes();
    int GetTotpWindowSeconds();
    int GetPasswordMinLength();
    bool GetPasswordRequireUpper();
    bool GetPasswordRequireSpecial();
    bool IsMfaRequiredForAdministrators();
    bool IsMfaRequiredForOtherUsers();
    void Invalidate(string clave);
}
