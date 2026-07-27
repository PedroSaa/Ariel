using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeClasegConfiguration : IEntityTypeConfiguration<SeClaseg>
{
    public void Configure(EntityTypeBuilder<SeClaseg> builder)
    {
        builder.ToTable("SECLASEG");
        builder.HasKey(x => x.DFClasif);

        builder.Property(x => x.DFClasif).HasColumnName("DFClasif");
        builder.Property(x => x.DFNCLASIF).HasColumnName("DFNCLASIF").HasMaxLength(2).IsRequired();
        builder.Property(x => x.DFDClasif).HasColumnName("DFDClasif").HasMaxLength(15).IsRequired();
    }
}
