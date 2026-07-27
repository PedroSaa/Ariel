using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ContenidoConfiguration : IEntityTypeConfiguration<Contenido>
{
    public void Configure(EntityTypeBuilder<Contenido> builder)
    {
        builder.ToTable("contenidos");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.DocumentoId).HasColumnName("documento_id");
        builder.Property(c => c.Bytes).HasColumnName("bytes").IsRequired();
        builder.Property(c => c.ContentType).HasColumnName("content_type").HasMaxLength(100).IsRequired();
        builder.Property(c => c.CreadoEn).HasColumnName("creado_en");
        builder.Property(c => c.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasOne(c => c.Documento)
            .WithMany()
            .HasForeignKey(c => c.DocumentoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.DocumentoId);
    }
}
