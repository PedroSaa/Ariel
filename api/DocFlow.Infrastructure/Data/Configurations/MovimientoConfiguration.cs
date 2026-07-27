using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class MovimientoConfiguration : IEntityTypeConfiguration<Movimiento>
{
    public void Configure(EntityTypeBuilder<Movimiento> builder)
    {
        builder.ToTable("movimientos");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.DocumentoId).HasColumnName("documento_id");
        builder.Property(m => m.UsuarioId).HasColumnName("usuario_id");
        builder.Property(m => m.Accion).HasColumnName("accion").HasMaxLength(50);
        builder.Property(m => m.Observacion).HasColumnName("observacion").HasMaxLength(500);
        builder.Property(m => m.DestinatarioId).HasColumnName("destinatario_id");
        builder.Property(m => m.FechaMovimiento).HasColumnName("fecha_movimiento");

        builder.HasIndex(m => m.DocumentoId);
    }
}
