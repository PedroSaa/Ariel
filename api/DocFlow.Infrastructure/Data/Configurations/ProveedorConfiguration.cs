using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("proveedores");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");

        // Rut — owned entity (value object)
        builder.OwnsOne(p => p.Rut, rut =>
        {
            rut.Property(r => r.Numero).HasColumnName("rut_numero");
            rut.Property(r => r.DigitoVerificador).HasColumnName("rut_digito_verificador").HasMaxLength(1);
        });

        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(200).IsRequired();
        builder.Property(p => p.Giro).HasColumnName("giro").HasMaxLength(200).IsRequired();
        builder.Property(p => p.Direccion).HasColumnName("direccion").HasMaxLength(300);
        builder.Property(p => p.Telefono).HasColumnName("telefono").HasMaxLength(20);
        builder.Property(p => p.Email).HasColumnName("email").HasMaxLength(200);
        builder.Property(p => p.Contacto).HasColumnName("contacto").HasMaxLength(200);

        builder.Property(p => p.Estado)
               .HasColumnName("estado")
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(p => p.CreadoEn).HasColumnName("creado_en");
    }
}
