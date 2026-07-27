using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ExpedienteConfiguration : IEntityTypeConfiguration<Expediente>
{
    public void Configure(EntityTypeBuilder<Expediente> builder)
    {
        builder.ToTable("expedientes");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.NumeroExpediente).HasColumnName("numero_expediente").HasMaxLength(50).IsRequired();
        builder.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        builder.Property(e => e.Descripcion).HasColumnName("descripcion").HasMaxLength(1000);
        builder.Property(e => e.TipoExpediente).HasColumnName("tipo_expediente").HasMaxLength(50);
        builder.Property(e => e.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");
        builder.Property(e => e.FechaCierre).HasColumnName("fecha_cierre");
        builder.Property(e => e.DepartamentoId).HasColumnName("departamento_id");
        builder.Property(e => e.ResponsableId).HasColumnName("responsable_id");
        builder.Property(e => e.CreadoEn).HasColumnName("creado_en");
        builder.Property(e => e.ActualizadoEn).HasColumnName("actualizado_en");
        builder.Property(e => e.CreadoPor).HasColumnName("creado_por");

        builder.HasOne(e => e.Departamento)
               .WithMany()
               .HasForeignKey(e => e.DepartamentoId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.Responsable)
               .WithMany()
               .HasForeignKey(e => e.ResponsableId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.Documentos)
               .WithOne(ed => ed.Expediente)
               .HasForeignKey(ed => ed.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Hitos)
               .WithOne(h => h.Expediente)
               .HasForeignKey(h => h.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Bitacora)
               .WithOne(b => b.Expediente)
               .HasForeignKey(b => b.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Tareas)
               .WithOne(t => t.Expediente)
               .HasForeignKey(t => t.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.NumeroExpediente).IsUnique();
        builder.HasIndex(e => e.Estado);
        builder.HasIndex(e => e.FechaCreacion);
        builder.HasIndex(e => e.DepartamentoId);
        builder.HasIndex(e => e.ResponsableId);
    }
}
