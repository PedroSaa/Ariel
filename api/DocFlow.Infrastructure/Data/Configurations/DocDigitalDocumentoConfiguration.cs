using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class DocDigitalDocumentoConfiguration : IEntityTypeConfiguration<DocDigitalDocumento>
{
    public void Configure(EntityTypeBuilder<DocDigitalDocumento> builder)
    {
        builder.ToTable("doc_digital_documentos");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");

        builder.Property(d => d.DocumentoId)
               .HasColumnName("documento_id")
               .IsRequired();

        builder.Property(d => d.DocDigitalId)
               .HasColumnName("doc_digital_id")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(d => d.Cite)
               .HasColumnName("cite")
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(d => d.Estado)
               .HasColumnName("estado")
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(d => d.FechaUltimaActualizacion)
               .HasColumnName("fecha_ultima_actualizacion");

        // FK to Documento
        builder.HasOne(d => d.Documento)
               .WithMany()
               .HasForeignKey(d => d.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        // Unique index on DocDigitalId to prevent duplicate registrations
        builder.HasIndex(d => d.DocDigitalId).IsUnique();

        builder.HasIndex(d => d.DocumentoId);
        builder.HasIndex(d => d.Estado);
    }
}
