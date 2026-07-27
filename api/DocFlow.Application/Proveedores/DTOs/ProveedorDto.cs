namespace DocFlow.Application.Proveedores.DTOs;

// ── Full detail DTO ──
public record ProveedorDto(
    Guid Id,
    string Rut,
    string Nombre,
    string Giro,
    string Direccion,
    string Telefono,
    string Email,
    string Contacto,
    string Estado,
    string CreadoEn);
