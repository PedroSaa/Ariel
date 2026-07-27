using DocFlow.Domain.Entities.RRHH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations.RRHH;

public class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("rrhh_permisos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.SolicitanteId).HasColumnName("solicitante_id");
        builder.Property(p => p.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(p => p.Motivo).HasColumnName("motivo").HasMaxLength(500).IsRequired();
        builder.Property(p => p.Descripcion).HasColumnName("descripcion").HasMaxLength(1000);
        builder.Property(p => p.FechaInicio).HasColumnName("fecha_inicio");
        builder.Property(p => p.FechaFin).HasColumnName("fecha_fin");
        builder.Property(p => p.EsJornadaCompleta).HasColumnName("es_jornada_completa");
        builder.Property(p => p.HoraInicio).HasColumnName("hora_inicio");
        builder.Property(p => p.HoraFin).HasColumnName("hora_fin");
        builder.Property(p => p.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.MotivoRechazo).HasColumnName("motivo_rechazo").HasMaxLength(1000);
        builder.Property(p => p.AprobadoPor).HasColumnName("aprobado_por");
        builder.Property(p => p.AprobadoEn).HasColumnName("aprobado_en");
        builder.Property(p => p.RechazadoPor).HasColumnName("rechazado_por");
        builder.Property(p => p.RechazadoEn).HasColumnName("rechazado_en");
        builder.Property(p => p.CreadoPor).HasColumnName("creado_por");
        builder.Property(p => p.CreadoEn).HasColumnName("creado_en");
        builder.Property(p => p.ActualizadoEn).HasColumnName("actualizado_en");

        builder.Navigation(p => p.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(p => p.Historial, h =>
        {
            h.ToTable("rrhh_permiso_historial");
            h.WithOwner().HasForeignKey("permiso_id");

            h.HasKey(x => x.Id);
            h.Property(x => x.Id).HasColumnName("id");
            h.Property(x => x.Accion).HasColumnName("accion").HasMaxLength(50).IsRequired();
            h.Property(x => x.EstadoAnterior).HasColumnName("estado_anterior").HasConversion<string>().HasMaxLength(20);
            h.Property(x => x.EstadoNuevo).HasColumnName("estado_nuevo").HasConversion<string>().HasMaxLength(20).IsRequired();
            h.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            h.Property(x => x.OcurridoEn).HasColumnName("ocurrido_en");
            h.Property(x => x.Detalle).HasColumnName("detalle").HasMaxLength(500);
        });

        builder.HasIndex(p => p.SolicitanteId);
        builder.HasIndex(p => p.Estado);
        builder.HasIndex(p => p.FechaInicio);
        builder.HasIndex(p => new { p.SolicitanteId, p.Estado });
    }
}
