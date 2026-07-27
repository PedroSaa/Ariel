using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class VersionDocumentoOnlineConfiguration : IEntityTypeConfiguration<VersionDocumentoOnline>
{
    public void Configure(EntityTypeBuilder<VersionDocumentoOnline> builder)
    {
        builder.ToTable("versiones_documento_online");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Id).HasColumnName("id");
        builder.Property(v => v.DocumentoOnlineId).HasColumnName("documento_online_id");
        builder.Property(v => v.VersionNumero).HasColumnName("version_numero");
        builder.Property(v => v.ContenidoRuta).HasColumnName("contenido_ruta").HasMaxLength(1000).IsRequired();
        builder.Property(v => v.TamanoBytes).HasColumnName("tamano_bytes");
        builder.Property(v => v.CreadoPorId).HasColumnName("creado_por_id");
        builder.Property(v => v.FechaCreacion).HasColumnName("fecha_creacion");

        // FK → DocumentoOnline
        builder.HasOne(v => v.DocumentoOnline)
               .WithMany(d => d.Versiones)
               .HasForeignKey(v => v.DocumentoOnlineId)
               .OnDelete(DeleteBehavior.Cascade);

        // FK → Usuario (CreadoPor)
        builder.HasOne(v => v.CreadoPor)
               .WithMany()
               .HasForeignKey(v => v.CreadoPorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(v => v.DocumentoOnlineId);
    }
}
