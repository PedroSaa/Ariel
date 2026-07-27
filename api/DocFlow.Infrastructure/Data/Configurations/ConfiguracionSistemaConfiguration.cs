using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ConfiguracionSistemaConfiguration : IEntityTypeConfiguration<ConfiguracionSistema>
{
    public void Configure(EntityTypeBuilder<ConfiguracionSistema> builder)
    {
        builder.ToTable("configuraciones_sistema");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Clave).HasColumnName("clave").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Valor).HasColumnName("valor").HasMaxLength(2000).IsRequired();
        builder.Property(c => c.Descripcion).HasColumnName("descripcion").HasMaxLength(500).IsRequired();
        builder.Property(c => c.CreadoEn).HasColumnName("creado_en");
        builder.Property(c => c.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasIndex(c => c.Clave).IsUnique();
    }
}
