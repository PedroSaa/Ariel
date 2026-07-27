namespace DocFlow.Application.Reportes.DTOs;

/// <summary>
/// A single row in a report, with dynamic column names.
/// Used as a typed wrapper for individual <see cref="Dictionary{string, object}"/> entries.
/// </summary>
public record ReporteRowDto(IReadOnlyDictionary<string, object> Columnas);
