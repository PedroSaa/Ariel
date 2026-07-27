using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ReporteConfiguration : IEntityTypeConfiguration<Reporte>
{
    public void Configure(EntityTypeBuilder<Reporte> builder)
    {
        builder.ToTable("reportes");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(30);
        builder.Property(r => r.Filtros).HasColumnName("filtros");
        builder.Property(r => r.FechaGeneracion).HasColumnName("fecha_generacion");
        builder.Property(r => r.GeneradoPorId).HasColumnName("generado_por_id");
        builder.Property(r => r.FormatoExportacion).HasColumnName("formato_exportacion").HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.ArchivoRuta).HasColumnName("archivo_ruta").HasMaxLength(500);

        builder.HasOne(r => r.GeneradoPor)
               .WithMany()
               .HasForeignKey(r => r.GeneradoPorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.GeneradoPorId);
        builder.HasIndex(r => r.FechaGeneracion);
    }
}
