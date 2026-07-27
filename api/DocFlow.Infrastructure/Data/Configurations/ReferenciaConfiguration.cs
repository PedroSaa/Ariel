using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ReferenciaConfiguration : IEntityTypeConfiguration<Referencia>
{
    public void Configure(EntityTypeBuilder<Referencia> builder)
    {
        builder.ToTable("referencias");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.DocumentoId).HasColumnName("documento_id");
        builder.Property(r => r.DocumentoReferenciadoId).HasColumnName("documento_referenciado_id");
        builder.Property(r => r.CreadoEn).HasColumnName("creado_en");

        builder.HasIndex(r => r.DocumentoId);
    }
}
