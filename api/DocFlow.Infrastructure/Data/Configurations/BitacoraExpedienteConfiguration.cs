using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class BitacoraExpedienteConfiguration : IEntityTypeConfiguration<BitacoraExpediente>
{
    public void Configure(EntityTypeBuilder<BitacoraExpediente> builder)
    {
        builder.ToTable("bitacora_expedientes");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id).HasColumnName("id");
        builder.Property(b => b.ExpedienteId).HasColumnName("expediente_id");
        builder.Property(b => b.Fecha).HasColumnName("fecha");
        builder.Property(b => b.UsuarioId).HasColumnName("usuario_id");
        builder.Property(b => b.Accion).HasColumnName("accion").HasMaxLength(100).IsRequired();
        builder.Property(b => b.Detalle).HasColumnName("detalle").HasMaxLength(2000);
        builder.Property(b => b.EntidadAfectada).HasColumnName("entidad_afectada").HasMaxLength(50);
        builder.Property(b => b.EntidadId).HasColumnName("entidad_id");
        builder.Property(b => b.CreadoEn).HasColumnName("creado_en");

        builder.HasOne(b => b.Expediente)
               .WithMany(e => e.Bitacora)
               .HasForeignKey(b => b.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Usuario)
               .WithMany()
               .HasForeignKey(b => b.UsuarioId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => b.ExpedienteId);
        builder.HasIndex(b => new { b.ExpedienteId, b.Fecha });
        builder.HasIndex(b => b.Fecha);
    }
}
