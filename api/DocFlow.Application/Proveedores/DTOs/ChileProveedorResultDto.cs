namespace DocFlow.Application.Proveedores.DTOs;

/// <summary>
/// Result from ChileProveedor verification lookup.
/// Includes auto-fill data when found, or a warning when not.
/// </summary>
public record ChileProveedorResultDto(
    bool Encontrado,
    string? RazonSocial = null,
    string? Giro = null,
    string? Direccion = null,
    string? Advertencia = null);
