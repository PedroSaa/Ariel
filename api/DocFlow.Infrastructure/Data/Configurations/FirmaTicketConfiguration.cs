using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class FirmaTicketConfiguration : IEntityTypeConfiguration<FirmaTicket>
{
    public void Configure(EntityTypeBuilder<FirmaTicket> builder)
    {
        builder.ToTable("firma_tickets");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.DocumentoId)
               .HasColumnName("documento_id")
               .IsRequired();

        builder.Property(t => t.ExternalTicketId)
               .HasColumnName("external_ticket_id")
               .HasMaxLength(200);

        builder.Property(t => t.Estado)
               .HasColumnName("estado")
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(t => t.SolicitadoPor)
               .HasColumnName("solicitado_por")
               .IsRequired();

        builder.Property(t => t.FechaSolicitud)
               .HasColumnName("fecha_solicitud")
               .IsRequired();

        builder.Property(t => t.FechaValidacion)
               .HasColumnName("fecha_validacion");

        builder.Property(t => t.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(1000);

        builder.Property(t => t.CreadoEn)
               .HasColumnName("creado_en")
               .IsRequired();

        builder.Property(t => t.ActualizadoEn)
               .HasColumnName("actualizado_en")
               .IsRequired();

        // FK to Documento
        builder.HasOne<Domain.Entities.Documento>()
               .WithMany()
               .HasForeignKey(t => t.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(t => t.DocumentoId).HasDatabaseName("ix_firma_tickets_documento_id");
        builder.HasIndex(t => t.Estado).HasDatabaseName("ix_firma_tickets_estado");
        builder.HasIndex(t => t.SolicitadoPor).HasDatabaseName("ix_firma_tickets_solicitado_por");
    }
}
