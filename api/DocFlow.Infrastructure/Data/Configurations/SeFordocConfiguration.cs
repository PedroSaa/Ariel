using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SeFordocConfiguration : IEntityTypeConfiguration<SeFordoc>
{
    public void Configure(EntityTypeBuilder<SeFordoc> builder)
    {
        builder.ToTable("SEFORDOC");
        builder.HasKey(x => x.TipoCod);

        builder.Property(x => x.TipoCod).HasColumnName("tipo_cod");
        builder.Property(x => x.TipoRec).HasColumnName("TIPO_REC");
        builder.Property(x => x.TipoInt).HasColumnName("TIPO_INT");
        builder.Property(x => x.TipoDesc).HasColumnName("tipo_desc").HasMaxLength(100).IsRequired();
        builder.Property(x => x.CorrN).HasColumnName("CORRN");
        builder.Property(x => x.CorrFecha).HasColumnName("CORRFECHA");
        builder.Property(x => x.TipoEnv).HasColumnName("TIPO_ENV");
        builder.Property(x => x.SeFordocVistaI).HasColumnName("SEFORDOCVISTAI");
        builder.Property(x => x.SeFordocVistaE).HasColumnName("SEFORDOCVISTAE");
        builder.Property(x => x.SeFordocVistaR).HasColumnName("SEFORDOCVISTAR");
        builder.Property(x => x.SeFordocFormatoNum).HasColumnName("SEFORDOCFORMATONUM").HasMaxLength(40);
    }
}
