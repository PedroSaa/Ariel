namespace DocFlow.Application.Despacho.DTOs;

public record AlertaPlazoDto(
    Guid DocumentoId,
    string Numero,
    string Estado,
    DateTime FechaPlazo,
    string TipoAlerta,   // "Vencido" | "PorVencer"
    double HorasRestantes,
    string? Materia = null);
