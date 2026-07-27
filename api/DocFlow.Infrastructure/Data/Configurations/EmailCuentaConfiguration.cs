using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class EmailCuentaConfiguration : IEntityTypeConfiguration<EmailCuenta>
{
    public void Configure(EntityTypeBuilder<EmailCuenta> builder)
    {
        builder.ToTable("email_cuentas");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");

        builder.Property(c => c.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.Protocolo)
            .HasColumnName("protocolo")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(c => c.Host)
            .HasColumnName("host")
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(c => c.Puerto)
            .HasColumnName("puerto")
            .IsRequired();

        builder.Property(c => c.UsarSsl)
            .HasColumnName("usar_ssl")
            .IsRequired();

        builder.Property(c => c.Usuario)
            .HasColumnName("usuario")
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(c => c.CredencialProtegida)
            .HasColumnName("credencial_protegida")
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(c => c.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.CreadoEn).HasColumnName("creado_en");
        builder.Property(c => c.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasIndex(c => c.Estado);
        builder.HasIndex(c => c.Usuario);
    }
}
