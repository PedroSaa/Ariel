using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ArchivadorConfiguration : IEntityTypeConfiguration<Archivador>
{
    public void Configure(EntityTypeBuilder<Archivador> builder)
    {
        builder.ToTable("archivadores");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Anio).HasColumnName("anio");
        builder.Property(a => a.Mes).HasColumnName("mes");
        builder.Property(a => a.Caja).HasColumnName("caja").HasMaxLength(50).IsRequired();
        builder.Property(a => a.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
        builder.Property(a => a.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.CreadoEn).HasColumnName("creado_en");
        builder.Property(a => a.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasMany(a => a.Prestamos)
               .WithOne(p => p.Archivador)
               .HasForeignKey(p => p.ArchivadorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.Anio);
        builder.HasIndex(a => a.Mes);
        builder.HasIndex(a => new { a.Anio, a.Mes, a.Caja }).IsUnique();
        builder.HasIndex(a => a.Estado);
    }
}
