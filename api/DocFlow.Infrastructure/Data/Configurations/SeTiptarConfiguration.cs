using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeTiptarConfiguration : IEntityTypeConfiguration<SeTiptar>
{
    public void Configure(EntityTypeBuilder<SeTiptar> builder)
    {
        builder.ToTable("SETIPTAR");
        builder.HasKey(x => x.DFTACCION);

        builder.Property(x => x.DFTACCION).HasColumnName("DFTACCION").HasMaxLength(30).IsRequired();
        builder.Property(x => x.DFTACOBSV).HasColumnName("DFTACOBSV");
        builder.Property(x => x.DFTACDESC).HasColumnName("DFTACDESC").HasMaxLength(60);
    }
}
