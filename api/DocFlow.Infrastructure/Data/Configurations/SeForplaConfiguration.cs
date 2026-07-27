using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeForplaConfiguration : IEntityTypeConfiguration<SeForpla>
{
    public void Configure(EntityTypeBuilder<SeForpla> builder)
    {
        builder.ToTable("SEFORPLA");
        builder.HasKey(x => x.CodForm);

        builder.Property(x => x.CodForm).HasColumnName("codform").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Usucod).HasColumnName("USUCOD").HasMaxLength(25).IsRequired();
        builder.Property(x => x.TipoCod).HasColumnName("tipo_cod");
        builder.Property(x => x.NomForm).HasColumnName("nomform").HasMaxLength(30).IsRequired();
        builder.Property(x => x.BlobForm).HasColumnName("blobform").IsRequired();
        builder.Property(x => x.SisForm).HasColumnName("sisform").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ObsForm).HasColumnName("obsform").HasMaxLength(255);
        builder.Property(x => x.ExtForm).HasColumnName("extform").HasMaxLength(10).IsRequired();
        builder.Property(x => x.Alto).HasColumnName("alto");
        builder.Property(x => x.Ancho).HasColumnName("ancho");
    }
}
