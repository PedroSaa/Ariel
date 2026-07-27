using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Domain.Entities.NumeracionesDocumento;

namespace DocFlow.Infrastructure.Data.Mappings;

/// <summary>
/// Static mapper for ContadorNumeracion → DTO conversions.
/// Follows the same pattern as UsuarioSplitMapper (no AutoMapper profile needed).
/// </summary>
public static class CounterMapper
{
    public static CounterDto ToDto(this ContadorNumeracion entity)
        => new(
            entity.Id,
            entity.CodigoContador,
            entity.OrgDepCod,
            entity.NivelCod,
            entity.TipoCod,
            entity.DfTipo,
            entity.Periodicidad,
            entity.PeriodoRef,
            entity.UltimoValor,
            entity.Activo,
            entity.CreatedAt,
            entity.UpdatedAt);

    public static CounterListDto ToListDto(this ContadorNumeracion entity)
        => new(
            entity.Id,
            entity.CodigoContador,
            entity.OrgDepCod,
            entity.NivelCod,
            entity.TipoCod,
            entity.DfTipo,
            entity.Periodicidad,
            entity.PeriodoRef,
            entity.UltimoValor,
            entity.Activo);
}
