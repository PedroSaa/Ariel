using DocFlow.Domain.Enums;

namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// DTO representing an email classification rule.
/// </summary>
public record EmailClassificationRuleDto(
    Guid Id,
    Guid CuentaId,
    string Nombre,
    TipoReglaEmail Tipo,
    string Valor,
    TipoFormato Formato,
    Guid? DepartamentoDestinoId,
    int Orden,
    bool Activa);
