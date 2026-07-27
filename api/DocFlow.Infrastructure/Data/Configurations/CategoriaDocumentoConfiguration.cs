using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class CategoriaDocumentoConfiguration : IEntityTypeConfiguration<CategoriaDocumento>
{
    public void Configure(EntityTypeBuilder<CategoriaDocumento> builder)
    {
        builder.ToTable("categorias_documento");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(c => c.DepartamentoId).HasColumnName("departamento_id");
    }
}
