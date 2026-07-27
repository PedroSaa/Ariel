using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeFormaEnvioConfiguration : IEntityTypeConfiguration<SeFormaEnvio>
{
    public void Configure(EntityTypeBuilder<SeFormaEnvio> builder)
    {
        builder.ToTable("SeFormaEnvio");
        builder.HasKey(x => x.IdFormaEnvio);

        builder.Property(x => x.IdFormaEnvio).HasColumnName("IdFormaEnvio");
        builder.Property(x => x.FormaEnvio).HasColumnName("FormaEnvio").HasMaxLength(50).IsRequired();
    }
}
