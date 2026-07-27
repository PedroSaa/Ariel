using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class PrestamoConfiguration : IEntityTypeConfiguration<Prestamo>
{
    public void Configure(EntityTypeBuilder<Prestamo> builder)
    {
        builder.ToTable("prestamos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.ArchivadorId).HasColumnName("archivador_id");
        builder.Property(p => p.UsuarioId).HasColumnName("usuario_id");
        builder.Property(p => p.FechaPrestamo).HasColumnName("fecha_prestamo");
        builder.Property(p => p.FechaDevolucion).HasColumnName("fecha_devolucion");
        builder.Property(p => p.Observacion).HasColumnName("observacion").HasMaxLength(500);
        builder.Property(p => p.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.CreadoEn).HasColumnName("creado_en");

        builder.HasOne(p => p.Archivador)
               .WithMany(a => a.Prestamos)
               .HasForeignKey(p => p.ArchivadorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Usuario)
               .WithMany()
               .HasForeignKey(p => p.UsuarioId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.ArchivadorId);
        builder.HasIndex(p => p.UsuarioId);
        builder.HasIndex(p => p.FechaPrestamo);
    }
}
