using DocFlow.Domain.Entities.NumeracionesDocumento;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations.NumeracionesDocumento;

public class PlantillaNumeracionConfiguration : IEntityTypeConfiguration<PlantillaNumeracion>
{
    public void Configure(EntityTypeBuilder<PlantillaNumeracion> builder)
    {
        builder.ToTable("plantillas_numeracion");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id")
            .ValueGeneratedNever(); // IDs fijos 0-8, no auto-increment

        builder.Property(p => p.Descripcion).HasColumnName("descripcion").HasMaxLength(255).IsRequired().HasDefaultValue("");
        builder.Property(p => p.Patron).HasColumnName("patron").HasMaxLength(200);
        builder.Property(p => p.Activo).HasColumnName("activo").IsRequired().HasDefaultValue(true);
    }
}
