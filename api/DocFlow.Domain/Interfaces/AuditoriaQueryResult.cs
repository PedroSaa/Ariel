using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public record AuditoriaQueryResult(RegistroAuditoria Registro, string? UsuarioNombre);
