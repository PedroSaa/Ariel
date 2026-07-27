using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class MarcajeConfiguration : IEntityTypeConfiguration<Marcaje>
{
    public void Configure(EntityTypeBuilder<Marcaje> builder)
    {
        builder.ToTable("marcajes");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.EmpleadoId).HasColumnName("empleado_id").IsRequired();
        builder.Property(m => m.Tipo)
            .HasColumnName("tipo")
            .HasConversion(
                value => value == TipoMarcaje.Entrada ? "entrada" : "salida",
                value => string.Equals(value, "salida", StringComparison.OrdinalIgnoreCase)
                    ? TipoMarcaje.Salida
                    : TipoMarcaje.Entrada)
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(m => m.FechaHora).HasColumnName("fecha_hora").IsRequired();
        builder.Property(m => m.FechaLocal).HasColumnName("fecha_local").HasColumnType("date").IsRequired();
        builder.Property(m => m.DepartamentoId).HasColumnName("departamento_id").IsRequired();
        builder.Property(m => m.Ubicacion).HasColumnName("ubicacion").HasMaxLength(250);
        builder.Property(m => m.CreadoEn).HasColumnName("creado_en").IsRequired();
        builder.Property(m => m.RegistradoPor).HasColumnName("registrado_por").IsRequired();

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(m => m.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Departamento>()
            .WithMany()
            .HasForeignKey(m => m.DepartamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(m => m.RegistradoPor)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.EmpleadoId, m.FechaLocal });
        builder.HasIndex(m => new { m.DepartamentoId, m.FechaLocal });
        builder.HasIndex(m => new { m.EmpleadoId, m.FechaHora });
    }
}
