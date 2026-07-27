namespace DocFlow.Application.Catalogos.DTOs;

public record UsuarioResumenDto(Guid Id, string NombreCompleto, string Email, string Rol, Guid? DepartamentoId, string? Usucod = null);
