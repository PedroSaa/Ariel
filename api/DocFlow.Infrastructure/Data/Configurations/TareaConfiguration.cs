using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class TareaConfiguration : IEntityTypeConfiguration<Tarea>
{
    public void Configure(EntityTypeBuilder<Tarea> builder)
    {
        builder.ToTable("tareas");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.DocumentoId).HasColumnName("documento_id");
        builder.Property(t => t.Descripcion).HasColumnName("descripcion").HasMaxLength(500).IsRequired();
        builder.Property(t => t.AsignadoAId).HasColumnName("asignado_a_id");
        builder.Property(t => t.MandanteId).HasColumnName("mandante_id");
        builder.Property(t => t.Observacion).HasColumnName("observacion").HasMaxLength(1000);
        builder.Property(t => t.Respuesta).HasColumnName("respuesta").HasMaxLength(2000);
        builder.Property(t => t.FechaRespuesta)
            .HasColumnName("fecha_respuesta")
            .HasConversion(v => ToUtc(v), v => ToUtc(v));
        builder.Property(t => t.FechaCumplimiento)
            .HasColumnName("fecha_cumplimiento")
            .HasConversion(v => ToUtc(v), v => ToUtc(v));
        builder.Property(t => t.Completada).HasColumnName("completada");
        builder.Property(t => t.Anulada).HasColumnName("anulado");
        builder.Property(t => t.CreadoEn)
            .HasColumnName("creado_en")
            .HasConversion(v => ToUtc(v), v => ToUtc(v));
        builder.Property(t => t.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .HasConversion(v => ToUtc(v), v => ToUtc(v));

        builder.HasIndex(t => t.DocumentoId);
        builder.HasIndex(t => t.AsignadoAId);
        builder.HasIndex(t => t.MandanteId);

        builder.HasOne(t => t.AsignadoA)
            .WithMany()
            .HasForeignKey(t => t.AsignadoAId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.Mandante)
            .WithMany()
            .HasForeignKey(t => t.MandanteId)
            .OnDelete(DeleteBehavior.Restrict);

    }

    private static DateTime ToUtc(DateTime value)
        => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        };

    private static DateTime? ToUtc(DateTime? value)
        => value.HasValue ? ToUtc(value.Value) : null;
}
