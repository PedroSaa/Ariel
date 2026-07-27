using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeremConfiguration : IEntityTypeConfiguration<Serem>
{
    public void Configure(EntityTypeBuilder<Serem> builder)
    {
        builder.ToTable("SEREM");
        builder.HasKey(x => x.RemCod);

        builder.Property(x => x.RemCod).HasColumnName("REMCod").HasMaxLength(20).IsRequired();
        builder.Property(x => x.RemRutValid).HasColumnName("REMRUTVALID");
        builder.Property(x => x.RemSector).HasColumnName("REMSECTOR").HasMaxLength(20);
        builder.Property(x => x.RemNomb).HasColumnName("REMNomb").HasMaxLength(60).IsRequired();
        builder.Property(x => x.RemComuna).HasColumnName("REMECOMUNA").HasMaxLength(18);
        builder.Property(x => x.RemNro).HasColumnName("REMNRO");
        builder.Property(x => x.RemEmail).HasColumnName("REMEMAIL").HasMaxLength(30);
        builder.Property(x => x.RemFax).HasColumnName("REMFAX").HasMaxLength(10);
        builder.Property(x => x.RemRut).HasColumnName("REMRUT").HasMaxLength(12);
        builder.Property(x => x.RemDirec).HasColumnName("REMDIREC").HasMaxLength(60);
        builder.Property(x => x.RemTelef).HasColumnName("REMTELEF").HasMaxLength(10);
        builder.Property(x => x.RemTipo).HasColumnName("REMTIPO").HasMaxLength(3).IsRequired();
        builder.Property(x => x.RemZip).HasColumnName("REMZIP").HasMaxLength(40);
        builder.Property(x => x.RemRegion).HasColumnName("REMREGION").HasMaxLength(40);
        builder.Property(x => x.RemBlock).HasColumnName("REMBLOCK").HasMaxLength(60);
        builder.Property(x => x.RemCalle).HasColumnName("REMCALLE").HasMaxLength(60);
        builder.Property(x => x.RemCodDocDigital).HasColumnName("REMCODDOCDIGITAL");

        builder.HasOne(x => x.Tipo)
            .WithMany(x => x.Serems)
            .HasForeignKey(x => x.RemTipo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
