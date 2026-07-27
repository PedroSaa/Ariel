using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class RespaldoConfiguration : IEntityTypeConfiguration<Respaldo>
{
    public void Configure(EntityTypeBuilder<Respaldo> builder)
    {
        builder.ToTable("respaldos");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.Nombre).HasColumnName("nombre").HasMaxLength(200).IsRequired();
        builder.Property(r => r.FechaCreacion).HasColumnName("fecha_creacion");
        builder.Property(r => r.TamanioBytes).HasColumnName("tamanio_bytes");
        builder.Property(r => r.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.Ruta).HasColumnName("ruta").HasMaxLength(500).IsRequired();
    }
}
