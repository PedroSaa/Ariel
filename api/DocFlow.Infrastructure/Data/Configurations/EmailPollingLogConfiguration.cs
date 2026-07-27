using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class EmailPollingLogConfiguration : IEntityTypeConfiguration<EmailPollingLog>
{
    public void Configure(EntityTypeBuilder<EmailPollingLog> builder)
    {
        builder.ToTable("email_polling_logs");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");
        builder.Property(l => l.CuentaId).HasColumnName("cuenta_id").IsRequired();
        builder.Property(l => l.IniciadoEn).HasColumnName("iniciado_en").IsRequired();
        builder.Property(l => l.FinalizadoEn).HasColumnName("finalizado_en");
        builder.Property(l => l.Recibidos).HasColumnName("recibidos").IsRequired();
        builder.Property(l => l.Procesados).HasColumnName("procesados").IsRequired();
        builder.Property(l => l.Errores).HasColumnName("errores").IsRequired();
        builder.Property(l => l.ErrorMensaje).HasColumnName("error_mensaje").HasMaxLength(1000);

        builder.HasOne(l => l.Cuenta)
            .WithMany(c => c.PollingLogs)
            .HasForeignKey(l => l.CuentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(l => l.CuentaId);
        builder.HasIndex(l => l.IniciadoEn);
    }
}
