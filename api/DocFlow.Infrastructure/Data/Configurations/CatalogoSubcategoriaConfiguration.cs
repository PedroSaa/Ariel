using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class CatalogoSubcategoriaConfiguration : IEntityTypeConfiguration<CatalogoSubcategoria>
{
    public void Configure(EntityTypeBuilder<CatalogoSubcategoria> builder)
    {
        builder.ToTable("SESUBCATEGORIAS");
        builder.HasKey(x => new { x.CatCod, x.IdSubcategoria });

        builder.Property(x => x.CatCod).HasColumnName("CATCOD");
        builder.Property(x => x.IdSubcategoria).HasColumnName("IDSUBCATEGORIA");
        builder.Property(x => x.SubcatNombre).HasColumnName("SUBCATENOMBRE").HasMaxLength(200).IsRequired();
        builder.Property(x => x.SubcatDescripcion).HasColumnName("SUBCATEDESCRIPCION").HasMaxLength(200);

        builder.HasOne(x => x.Categoria)
            .WithMany(x => x.Subcategorias)
            .HasForeignKey(x => x.CatCod)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
