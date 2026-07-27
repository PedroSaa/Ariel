using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class HitoConfiguration : IEntityTypeConfiguration<Hito>
{
    public void Configure(EntityTypeBuilder<Hito> builder)
    {
        builder.ToTable("hitos");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id).HasColumnName("id");
        builder.Property(h => h.ExpedienteId).HasColumnName("expediente_id");
        builder.Property(h => h.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        builder.Property(h => h.Descripcion).HasColumnName("descripcion").HasMaxLength(1000);
        builder.Property(h => h.Fecha).HasColumnName("fecha");
        builder.Property(h => h.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Orden).HasColumnName("orden");
        builder.Property(h => h.Completado).HasColumnName("completado");
        builder.Property(h => h.ParentHitoId).HasColumnName("parent_hito_id");
        builder.Property(h => h.CreadoEn).HasColumnName("creado_en");
        builder.Property(h => h.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasOne(h => h.Expediente)
               .WithMany(e => e.Hitos)
               .HasForeignKey(h => h.ExpedienteId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.ParentHito)
               .WithMany(h => h.HitosHijos)
               .HasForeignKey(h => h.ParentHitoId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => h.ExpedienteId);
        builder.HasIndex(h => h.ParentHitoId);
        builder.HasIndex(h => new { h.ExpedienteId, h.Orden });
    }
}
