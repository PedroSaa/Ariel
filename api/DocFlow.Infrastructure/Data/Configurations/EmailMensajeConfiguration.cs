using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class EmailMensajeConfiguration : IEntityTypeConfiguration<EmailMensaje>
{
    public void Configure(EntityTypeBuilder<EmailMensaje> builder)
    {
        builder.ToTable("email_mensajes");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.CuentaId).HasColumnName("cuenta_id").IsRequired();

        builder.Property(m => m.MessageId)
            .HasColumnName("message_id")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(m => m.Remitente)
            .HasColumnName("remitente")
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(m => m.Asunto)
            .HasColumnName("asunto")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(m => m.BodyPreview)
            .HasColumnName("body_preview")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(m => m.RecibidoEn).HasColumnName("recibido_en").IsRequired();
        builder.Property(m => m.TieneAdjuntos).HasColumnName("tiene_adjuntos").IsRequired();

        builder.Property(m => m.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.FormatoClasificado)
            .HasColumnName("formato_clasificado")
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(m => m.DepartamentoDestinoId).HasColumnName("departamento_destino_id");
        builder.Property(m => m.DocumentoId).HasColumnName("documento_id");
        builder.Property(m => m.ErrorMensaje).HasColumnName("error_mensaje").HasMaxLength(1000);
        builder.Property(m => m.CreadoEn).HasColumnName("creado_en");
        builder.Property(m => m.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasOne(m => m.Cuenta)
            .WithMany(c => c.Mensajes)
            .HasForeignKey(m => m.CuentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Documento)
            .WithMany()
            .HasForeignKey(m => m.DocumentoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(m => m.DepartamentoDestino)
            .WithMany()
            .HasForeignKey(m => m.DepartamentoDestinoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(m => new { m.CuentaId, m.MessageId }).IsUnique();
        builder.HasIndex(m => m.Estado);
        builder.HasIndex(m => m.RecibidoEn);
    }
}
