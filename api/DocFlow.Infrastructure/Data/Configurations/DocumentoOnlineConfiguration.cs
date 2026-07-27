using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class DocumentoOnlineConfiguration : IEntityTypeConfiguration<DocumentoOnline>
{
    public void Configure(EntityTypeBuilder<DocumentoOnline> builder)
    {
        builder.ToTable("documentos_online");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.DocumentoId).HasColumnName("documento_id");
        builder.Property(d => d.PlantillaRuta).HasColumnName("plantilla_ruta").HasMaxLength(500).IsRequired();
        builder.Property(d => d.ContenidoEstado).HasColumnName("contenido_estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.VersionActual).HasColumnName("version_actual");
        builder.Property(d => d.EditadoPorId).HasColumnName("editado_por_id");
        builder.Property(d => d.FechaEdicion).HasColumnName("fecha_edicion");
        builder.Property(d => d.CreadoEn).HasColumnName("creado_en");
        builder.Property(d => d.ActualizadoEn).HasColumnName("actualizado_en");

        // FK → Documento
        builder.HasOne(d => d.Documento)
               .WithOne(d => d.DocumentoOnline)
               .HasForeignKey<DocumentoOnline>(d => d.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        // FK → Usuario (EditadoPor)
        builder.HasOne(d => d.EditadoPor)
               .WithMany()
               .HasForeignKey(d => d.EditadoPorId)
               .OnDelete(DeleteBehavior.SetNull);

        // Navegación a versiones
        builder.HasMany(d => d.Versiones)
               .WithOne(v => v.DocumentoOnline)
               .HasForeignKey(v => v.DocumentoOnlineId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => d.DocumentoId).IsUnique();
    }
}
