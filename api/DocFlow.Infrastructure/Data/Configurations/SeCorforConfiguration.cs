using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeCorforConfiguration : IEntityTypeConfiguration<SeCorfor>
{
    public void Configure(EntityTypeBuilder<SeCorfor> builder)
    {
        builder.ToTable("SECORFOR");
        builder.HasKey(x => x.CorrTip);

        builder.Property(x => x.CorrTip).HasColumnName("CORRTIP").HasMaxLength(8).IsRequired();
        builder.Property(x => x.CorrNro).HasColumnName("CORRNRO");
        builder.Property(x => x.CorrDes).HasColumnName("CORRDES").HasMaxLength(60).IsRequired();
        builder.Property(x => x.CorrFch).HasColumnName("CORRFCH");
    }
}
