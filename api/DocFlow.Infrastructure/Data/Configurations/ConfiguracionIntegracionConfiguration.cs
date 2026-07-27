using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ConfiguracionIntegracionConfiguration : IEntityTypeConfiguration<ConfiguracionIntegracion>
{
    public void Configure(EntityTypeBuilder<ConfiguracionIntegracion> builder)
    {
        builder.ToTable("configuraciones_integracion");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(30);
        builder.Property(c => c.BaseUrl).HasColumnName("base_url").HasMaxLength(500).IsRequired();
        builder.Property(c => c.ApiKey).HasColumnName("api_key").HasMaxLength(500).IsRequired();
        builder.Property(c => c.Activo).HasColumnName("activo");
        builder.Property(c => c.CreadoEn).HasColumnName("creado_en");
        builder.Property(c => c.ActualizadoEn).HasColumnName("actualizado_en");
    }
}
