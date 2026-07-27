namespace DocFlow.Infrastructure.Services;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public bool Enabled { get; set; } = false;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string FromAddress { get; set; } = "no-reply@municipiocabildo.cl";
    public string FromName { get; set; } = "Municipalidad de Cabildo";
    public bool UseStartTls { get; set; } = true;

    /// <summary>True when SMTP is enabled and a host is configured; otherwise fall back to logging.</summary>
    public bool IsUsable => Enabled && !string.IsNullOrWhiteSpace(Host);
}
