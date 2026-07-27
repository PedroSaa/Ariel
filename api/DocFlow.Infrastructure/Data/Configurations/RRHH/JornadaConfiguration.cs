using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations.RRHH;

public class JornadaConfiguration : IEntityTypeConfiguration<Jornada>
{
    public void Configure(EntityTypeBuilder<Jornada> builder)
    {
        builder.ToTable("rrhh_jornadas");

        builder.HasKey(j => j.Id);

        builder.Property(j => j.Id).HasColumnName("id");
        builder.Property(j => j.Nombre).HasColumnName("nombre").HasMaxLength(120).IsRequired();
        builder.Property(j => j.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
        builder.Property(j => j.Activa).HasColumnName("activa").IsRequired();
        builder.Property(j => j.ToleranciaAtrasoMinutos).HasColumnName("tolerancia_atraso_minutos").IsRequired();
        builder.Property(j => j.CreadoPor).HasColumnName("creado_por").IsRequired();
        builder.Property(j => j.CreadoEn).HasColumnName("creado_en").IsRequired();
        builder.Property(j => j.ActualizadoEn).HasColumnName("actualizado_en").IsRequired();

        builder.Navigation(j => j.Bloques).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(j => j.Bloques, bloque =>
        {
            bloque.ToTable("rrhh_jornada_bloques");
            bloque.WithOwner().HasForeignKey("jornada_id");

            // Composite key: (jornada_id, dia_semana) — one bloque per day per jornada
            bloque.HasKey("jornada_id", nameof(JornadaBloque.DiaSemana));
            bloque.Property<Guid>("jornada_id").ValueGeneratedNever();
            bloque.Property(b => b.DiaSemana).HasColumnName("dia_semana").HasConversion<int>().IsRequired();
            bloque.Property(b => b.HoraInicio).HasColumnName("hora_inicio").IsRequired();
            bloque.Property(b => b.HoraFin).HasColumnName("hora_fin").IsRequired();
            bloque.Property(b => b.MinutosColacion).HasColumnName("minutos_colacion").IsRequired();
        });

        builder.HasIndex(j => j.Nombre);
        builder.HasIndex(j => j.Activa);
        builder.HasIndex(j => new { j.Nombre, j.Activa });
    }
}
