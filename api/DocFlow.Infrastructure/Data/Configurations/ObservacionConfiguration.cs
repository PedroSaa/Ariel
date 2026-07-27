using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ObservacionConfiguration : IEntityTypeConfiguration<Observacion>
{
    public void Configure(EntityTypeBuilder<Observacion> builder)
    {
        builder.ToTable("observaciones");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.DocumentoId).HasColumnName("documento_id");
        builder.Property(o => o.UsuarioId).HasColumnName("usuario_id");
        builder.Property(o => o.Texto).HasColumnName("texto").HasMaxLength(2000).IsRequired();
        builder.Property(o => o.CreadoEn).HasColumnName("creado_en");

        builder.HasIndex(o => o.DocumentoId);
    }
}
