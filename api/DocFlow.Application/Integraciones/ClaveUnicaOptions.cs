namespace DocFlow.Application.Integraciones;

public class ClaveUnicaOptions
{
    public const string SectionName = "ClaveUnica";
    public bool Enabled { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
    public string TokenUrl { get; set; } = string.Empty;
    public string JwksUrl { get; set; } = string.Empty;
    public string AuthorizationUrl { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string FrontendRedirectUrl { get; set; } = string.Empty;
}
