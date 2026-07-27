namespace DocFlow.Application.Documentos.Online.DTOs;

public class DocumentoOnlineResponseDto
{
    public string Estado { get; set; } = string.Empty;
    public int VersionActual { get; set; }
    public string EditorUrl { get; set; } = string.Empty;
    public string? EditadoPor { get; set; }
    public DateTime? FechaEdicion { get; set; }
}
