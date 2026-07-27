using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("roles");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(r => r.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
        builder.Property(r => r.EsSistema).HasColumnName("es_sistema");
        builder.Property(r => r.CodigoSistema).HasColumnName("codigo_sistema").HasMaxLength(50);
        builder.Property(r => r.Grupo).HasColumnName("grupo").HasConversion<string>().HasMaxLength(50);

        builder.HasMany(r => r.Usuarios)
               .WithOne(u => u.Rol)
               .HasForeignKey(u => u.RolId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(r => r.RolPermisos)
               .WithOne(rp => rp.Rol)
               .HasForeignKey(rp => rp.RolId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.Nombre).IsUnique();
    }
}
