using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class FormatoDocumentoConfiguration : IEntityTypeConfiguration<FormatoDocumento>
{
    public void Configure(EntityTypeBuilder<FormatoDocumento> builder)
    {
        builder.ToTable("formatos_documento");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.Codigo).HasColumnName("codigo").HasMaxLength(10).IsRequired();
        builder.Property(f => f.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
    }
}
