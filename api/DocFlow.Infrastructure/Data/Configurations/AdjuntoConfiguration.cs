using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class AdjuntoConfiguration : IEntityTypeConfiguration<Adjunto>
{
    public void Configure(EntityTypeBuilder<Adjunto> builder)
    {
        builder.ToTable("adjuntos");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.DocumentoId).HasColumnName("documento_id");
        builder.Property(a => a.NombreArchivo).HasColumnName("nombre_archivo").HasMaxLength(300).IsRequired();
        builder.Property(a => a.Url).HasColumnName("url").HasMaxLength(1000).IsRequired();
        builder.Property(a => a.Tamano).HasColumnName("tamano");
        builder.Property(a => a.CreadoEn).HasColumnName("creado_en");
        builder.Property(a => a.ContenidoBytes).HasColumnName("contenido_bytes").IsRequired(false);

        builder.HasIndex(a => a.DocumentoId);
    }
}
