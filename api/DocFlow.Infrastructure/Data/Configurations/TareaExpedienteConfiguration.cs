using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class TareaExpedienteConfiguration : IEntityTypeConfiguration<TareaExpediente>
{
    public void Configure(EntityTypeBuilder<TareaExpediente> builder)
    {
        builder.ToTable("tarea_expedientes");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.ExpedienteId).HasColumnName("expediente_id");
        builder.Property(t => t.Descripcion).HasColumnName("descripcion").HasMaxLength(500).IsRequired();
        builder.Property(t => t.AsignadoAId).HasColumnName("asignado_a_id");
        builder.Property(t => t.FechaVencimiento).HasColumnName("fecha_vencimiento");
        builder.Property(t => t.Completada).HasColumnName("completada");
        builder.Property(t => t.FechaCompletado).HasColumnName("fecha_completado");
        builder.Property(t => t.CompletadoPorId).HasColumnName("completado_por_id");
        builder.Property(t => t.CreadoEn).HasColumnName("creado_en");
        builder.Property(t => t.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasOne(t => t.Expediente)
               .WithMany(e => e.Tareas)
               .HasForeignKey(t => t.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.AsignadoA)
               .WithMany()
               .HasForeignKey(t => t.AsignadoAId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.CompletadoPor)
               .WithMany()
               .HasForeignKey(t => t.CompletadoPorId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(t => t.ExpedienteId);
        builder.HasIndex(t => t.AsignadoAId);
        builder.HasIndex(t => t.FechaVencimiento);
    }
}
