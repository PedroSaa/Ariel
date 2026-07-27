namespace DocFlow.Application.Documentos.Online.DTOs;

public class SaveResultDto
{
    public bool Success { get; set; }
    public int VersionNumero { get; set; }
    public string Estado { get; set; } = string.Empty;
}
