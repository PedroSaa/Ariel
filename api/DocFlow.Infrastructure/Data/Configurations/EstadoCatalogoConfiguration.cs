using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class EstadoCatalogoConfiguration : IEntityTypeConfiguration<EstadoCatalogo>
{
    public void Configure(EntityTypeBuilder<EstadoCatalogo> builder)
    {
        builder.ToTable("estados_documento");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(50).IsRequired();
    }
}
