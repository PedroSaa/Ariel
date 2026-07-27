using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class RegistroAuditoriaConfiguration : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("registros_auditoria");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.UsuarioId).HasColumnName("usuario_id");
        builder.Property(r => r.Accion).HasColumnName("accion").HasMaxLength(100).IsRequired();
        builder.Property(r => r.Entidad).HasColumnName("entidad").HasMaxLength(100).IsRequired();
        builder.Property(r => r.EntidadId).HasColumnName("entidad_id").HasMaxLength(100).IsRequired();
        builder.Property(r => r.Detalle).HasColumnName("detalle").HasMaxLength(2000).IsRequired();
        builder.Property(r => r.DireccionIp).HasColumnName("direccion_ip").HasMaxLength(45);
        builder.Property(r => r.UserAgent).HasColumnName("user_agent").HasMaxLength(500);
        builder.Property(r => r.CreadoEn).HasColumnName("creado_en");

        builder.HasIndex(r => new { r.UsuarioId, r.CreadoEn });
    }
}
