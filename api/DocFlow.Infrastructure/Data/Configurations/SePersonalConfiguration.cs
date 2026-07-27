using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

    public class SePersonalConfiguration : IEntityTypeConfiguration<SePersonal>
    {
        public void Configure(EntityTypeBuilder<SePersonal> builder)
        {
        builder.ToTable("sepersonal");
        builder.HasKey(x => x.Usucod);

        builder.Property(x => x.Usucod).HasColumnName("usucod").HasMaxLength(25).IsRequired();
        builder.Property(x => x.Nombres).HasColumnName("nombres").HasMaxLength(150).IsRequired();
        builder.Property(x => x.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(100).IsRequired();
        builder.Property(x => x.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Rut).HasColumnName("rut").HasMaxLength(20);
        builder.Property(x => x.Correo).HasColumnName("correo").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(x => x.Direccion).HasColumnName("direccion").HasMaxLength(250);
        builder.Property(x => x.Estado).HasColumnName("estado");
        builder.Property(x => x.CreadoEn).HasColumnName("creado_en");
        builder.Property(x => x.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasIndex(x => x.Correo).IsUnique();
        builder.HasIndex(x => x.Rut).IsUnique().HasFilter("rut IS NOT NULL");
    }
}
