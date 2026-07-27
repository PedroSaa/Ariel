using DocFlow.Domain.Entities.RRHH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations.RRHH;

public class AsignacionJornadaConfiguration : IEntityTypeConfiguration<AsignacionJornada>
{
    public void Configure(EntityTypeBuilder<AsignacionJornada> builder)
    {
        builder.ToTable("rrhh_jornada_asignaciones");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.JornadaId).HasColumnName("jornada_id").IsRequired();
        builder.Property(a => a.Nivel).HasColumnName("nivel").HasConversion<int>().IsRequired();
        builder.Property(a => a.DestinoId).HasColumnName("destino_id").IsRequired();
        builder.Property(a => a.FechaDesde).HasColumnName("fecha_desde").IsRequired();
        builder.Property(a => a.FechaHasta).HasColumnName("fecha_hasta");
        builder.Property(a => a.CreadoPor).HasColumnName("creado_por").IsRequired();
        builder.Property(a => a.CreadoEn).HasColumnName("creado_en").IsRequired();
        builder.Property(a => a.ActualizadoEn).HasColumnName("actualizado_en").IsRequired();

        // FK to rrhh_jornadas — no navigation property; restrict delete to protect audit history
        builder.HasOne<Jornada>()
            .WithMany()
            .HasForeignKey(a => a.JornadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.JornadaId).HasDatabaseName("IX_rrhh_jornada_asignaciones_jornada_id");
        builder.HasIndex(a => new { a.Nivel, a.DestinoId, a.FechaDesde })
            .HasDatabaseName("IX_rrhh_jornada_asignaciones_nivel_destino_desde");
        builder.HasIndex(a => new { a.Nivel, a.DestinoId })
            .HasDatabaseName("IX_rrhh_jornada_asignaciones_nivel_destino");
    }
}
