using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeremTipoConfiguration : IEntityTypeConfiguration<SeremTipo>
{
    public void Configure(EntityTypeBuilder<SeremTipo> builder)
    {
        builder.ToTable("SEREMTIP");
        builder.HasKey(x => x.RemTipo);

        builder.Property(x => x.RemTipo).HasColumnName("REMTIPO").HasMaxLength(3).IsRequired();
        builder.Property(x => x.RemDesc).HasColumnName("REMDESC").HasMaxLength(30).IsRequired();

        builder.HasMany(x => x.Serems)
            .WithOne(x => x.Tipo)
            .HasForeignKey(x => x.RemTipo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
