namespace DocFlow.Application.Documentos.Online.DTOs;

public class VersionDocumentoOnlineDto
{
    public int VersionNumero { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string CreadoPor { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
}
