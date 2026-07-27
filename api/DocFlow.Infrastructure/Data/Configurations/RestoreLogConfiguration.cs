using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class RestoreLogConfiguration : IEntityTypeConfiguration<RestoreLog>
{
    public void Configure(EntityTypeBuilder<RestoreLog> builder)
    {
        builder.ToTable("restore_logs");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.RespaldoId).HasColumnName("respaldo_id").IsRequired();
        builder.Property(r => r.FechaInicio).HasColumnName("fecha_inicio");
        builder.Property(r => r.FechaFin).HasColumnName("fecha_fin");
        builder.Property(r => r.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.MensajeError).HasColumnName("mensaje_error").HasMaxLength(1000);
    }
}
