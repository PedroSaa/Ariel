using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class DepartamentoConfiguration : IEntityTypeConfiguration<Departamento>
{
    public void Configure(EntityTypeBuilder<Departamento> builder)
    {
        builder.ToTable("departamentos");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id).HasColumnName("id_departamento");
        builder.Property(d => d.Nombre).HasColumnName("nombre").HasMaxLength(200).IsRequired();
        builder.Property(d => d.Codigo).HasColumnName("nivcod").HasMaxLength(20).IsRequired();
        builder.Property(d => d.Activo).HasColumnName("activo");
        builder.Property(d => d.CreadoEn).HasColumnName("creado_en");
        builder.Property(d => d.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasMany(d => d.Usuarios)
               .WithOne(u => u.Departamento)
               .HasForeignKey(u => u.DepartamentoId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
