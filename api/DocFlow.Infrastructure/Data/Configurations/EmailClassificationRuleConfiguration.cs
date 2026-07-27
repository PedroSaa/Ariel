using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class EmailClassificationRuleConfiguration : IEntityTypeConfiguration<EmailClassificationRule>
{
    public void Configure(EntityTypeBuilder<EmailClassificationRule> builder)
    {
        builder.ToTable("email_classification_rules");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.CuentaId).HasColumnName("cuenta_id").IsRequired();

        builder.Property(r => r.Nombre).HasColumnName("nombre").HasMaxLength(150).IsRequired();
        builder.Property(r => r.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(r => r.Valor).HasColumnName("valor").HasMaxLength(250).IsRequired();
        builder.Property(r => r.Formato).HasColumnName("formato").HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(r => r.DepartamentoDestinoId).HasColumnName("departamento_destino_id");
        builder.Property(r => r.Orden).HasColumnName("orden").IsRequired();
        builder.Property(r => r.Activa).HasColumnName("activa").IsRequired();
        builder.Property(r => r.CreadoEn).HasColumnName("creado_en");
        builder.Property(r => r.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasOne(r => r.Cuenta)
            .WithMany(c => c.Reglas)
            .HasForeignKey(r => r.CuentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.DepartamentoDestino)
            .WithMany()
            .HasForeignKey(r => r.DepartamentoDestinoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(r => new { r.CuentaId, r.Orden });
        builder.HasIndex(r => r.Activa);
    }
}
