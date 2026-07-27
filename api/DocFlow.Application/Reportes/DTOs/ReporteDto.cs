namespace DocFlow.Application.Reportes.DTOs;

/// <summary>
/// Report output returned to the client.
/// When <see cref="Formato"/> is <c>Pantalla</c>, <see cref="Datos"/> contains the inline data rows.
/// For Excel/PDF formats, <see cref="Datos"/> is null and the file is served via the download endpoint.
/// </summary>
public record ReporteDto(
    Guid Id,
    string Tipo,
    string Filtros,
    DateTime FechaGeneracion,
    Guid GeneradoPorId,
    string Formato,
    string? ArchivoRuta,
    IReadOnlyList<Dictionary<string, object>>? Datos);
