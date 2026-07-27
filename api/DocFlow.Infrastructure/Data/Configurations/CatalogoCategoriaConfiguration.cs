using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class CatalogoCategoriaConfiguration : IEntityTypeConfiguration<CatalogoCategoria>
{
    public void Configure(EntityTypeBuilder<CatalogoCategoria> builder)
    {
        builder.ToTable("SECATALO");
        builder.HasKey(x => x.CatCod);

        builder.Property(x => x.CatCod).HasColumnName("CATCOD");
        builder.Property(x => x.CatDesc).HasColumnName("CATDESC").HasMaxLength(60).IsRequired();

        builder.HasMany(x => x.Subcategorias)
            .WithOne(x => x.Categoria)
            .HasForeignKey(x => x.CatCod)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
