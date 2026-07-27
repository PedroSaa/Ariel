namespace DocFlow.Application.Documentos.Online.DTOs;

public class DocumentoOnlineConfigDto
{
    public Guid DocumentoOnlineId { get; set; }
    public Guid DocumentoId { get; set; }
    public string EditorUrl { get; set; } = string.Empty;
    public string DocumentUrl { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = string.Empty;
    public string EditorKey { get; set; } = string.Empty;
    public string Permissions { get; set; } = string.Empty;
    public int VersionActual { get; set; }
    public string Estado { get; set; } = string.Empty;
}
