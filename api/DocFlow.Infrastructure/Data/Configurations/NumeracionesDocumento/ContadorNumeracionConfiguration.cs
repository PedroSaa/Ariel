using DocFlow.Domain.Entities.NumeracionesDocumento;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations.NumeracionesDocumento;

public class ContadorNumeracionConfiguration : IEntityTypeConfiguration<ContadorNumeracion>
{
    public void Configure(EntityTypeBuilder<ContadorNumeracion> builder)
    {
        builder.ToTable("contadores_numeracion");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.CodigoContador).HasColumnName("codigo_contador").HasMaxLength(50).IsRequired();
        builder.Property(c => c.OrgDepCod).HasColumnName("org_dep_cod").HasMaxLength(20).IsRequired();
        builder.Property(c => c.NivelCod).HasColumnName("nivel_cod").HasMaxLength(20).IsRequired().HasDefaultValue("");
        builder.Property(c => c.TipoCod).HasColumnName("tipo_cod").IsRequired().HasDefaultValue(0);
        builder.Property(c => c.DfTipo).HasColumnName("df_tipo").HasMaxLength(1).IsRequired().HasDefaultValue("");
        builder.Property(c => c.Periodicidad).HasColumnName("periodicidad").HasMaxLength(10).IsRequired().HasDefaultValue("CONTINUO");
        builder.Property(c => c.PeriodoRef).HasColumnName("periodo_ref").HasMaxLength(7).IsRequired().HasDefaultValue("");
        builder.Property(c => c.UltimoValor).HasColumnName("ultimo_valor").IsRequired().HasDefaultValue(0L);
        builder.Property(c => c.Activo).HasColumnName("activo").IsRequired().HasDefaultValue(true);
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(c => c.CreatedBy).HasColumnName("created_by").HasMaxLength(100).IsRequired().HasDefaultValue("");
        builder.Property(c => c.UpdatedBy).HasColumnName("updated_by").HasMaxLength(100).IsRequired().HasDefaultValue("");

        builder.HasIndex(c => new
        {
            c.CodigoContador,
            c.OrgDepCod,
            c.NivelCod,
            c.TipoCod,
            c.DfTipo,
            c.PeriodoRef
        }).IsUnique().HasDatabaseName("uq_contador");
    }
}
