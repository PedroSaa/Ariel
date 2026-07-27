using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ExpedienteDocumentoConfiguration : IEntityTypeConfiguration<ExpedienteDocumento>
{
    public void Configure(EntityTypeBuilder<ExpedienteDocumento> builder)
    {
        builder.ToTable("expediente_documentos");
        builder.HasKey(ed => new { ed.ExpedienteId, ed.DocumentoId });

        builder.Property(ed => ed.ExpedienteId).HasColumnName("expediente_id");
        builder.Property(ed => ed.DocumentoId).HasColumnName("documento_id");
        builder.Property(ed => ed.FechaAgregado).HasColumnName("fecha_agregado");
        builder.Property(ed => ed.AgregadoPorId).HasColumnName("agregado_por_id");

        builder.HasOne(ed => ed.Expediente)
               .WithMany(e => e.Documentos)
               .HasForeignKey(ed => ed.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ed => ed.Documento)
               .WithMany()
               .HasForeignKey(ed => ed.DocumentoId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ed => ed.AgregadoPor)
               .WithMany()
               .HasForeignKey(ed => ed.AgregadoPorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ed => ed.DocumentoId);
        builder.HasIndex(ed => new { ed.ExpedienteId, ed.DocumentoId }).IsUnique();
    }
}
