using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class RespaldoConfigConfiguration : IEntityTypeConfiguration<RespaldoConfig>
{
    public void Configure(EntityTypeBuilder<RespaldoConfig> builder)
    {
        builder.ToTable("respaldos_config");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.IntervaloMinutos).HasColumnName("intervalo_minutos");
        builder.Property(x => x.Habilitado).HasColumnName("habilitado");
        builder.Property(x => x.MaxBackupCount).HasColumnName("max_backup_count");
        builder.Property(x => x.RetentionDays).HasColumnName("retention_days");
        builder.Property(x => x.OutputPath).HasColumnName("output_path").HasMaxLength(500).IsRequired();
        builder.Property(x => x.TimeoutMinutos).HasColumnName("timeout_minutos");
        builder.Property(x => x.ActualizadoEn).HasColumnName("actualizado_en");
    }
}
