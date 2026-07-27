using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("permisos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(p => p.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
        builder.Property(p => p.Grupo).HasColumnName("grupo").HasMaxLength(50).IsRequired();
        builder.Property(p => p.EsSistema).HasColumnName("es_sistema");

        builder.HasIndex(p => p.Nombre).IsUnique();
        builder.HasIndex(p => p.Grupo);
    }
}
