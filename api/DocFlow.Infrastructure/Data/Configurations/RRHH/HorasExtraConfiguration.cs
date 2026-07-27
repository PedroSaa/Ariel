using DocFlow.Domain.Entities.RRHH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations.RRHH;

public class HorasExtraConfiguration : IEntityTypeConfiguration<HorasExtra>
{
    public void Configure(EntityTypeBuilder<HorasExtra> builder)
    {
        builder.ToTable("rrhh_horas_extras");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id).HasColumnName("id");
        builder.Property(h => h.FuncionarioId).HasColumnName("funcionario_id");
        builder.Property(h => h.Fecha).HasColumnName("fecha");
        builder.Property(h => h.HoraInicio).HasColumnName("hora_inicio");
        builder.Property(h => h.HoraFin).HasColumnName("hora_fin");
        builder.Property(h => h.CantidadHoras).HasColumnName("cantidad_horas").HasPrecision(5, 2);
        builder.Property(h => h.Motivo).HasColumnName("motivo").HasMaxLength(500).IsRequired();
        builder.Property(h => h.Descripcion).HasColumnName("descripcion").HasMaxLength(1000);
        builder.Property(h => h.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(h => h.MotivoRechazo).HasColumnName("motivo_rechazo").HasMaxLength(1000);
        builder.Property(h => h.AprobadoPor).HasColumnName("aprobado_por");
        builder.Property(h => h.AprobadoEn).HasColumnName("aprobado_en");
        builder.Property(h => h.RechazadoPor).HasColumnName("rechazado_por");
        builder.Property(h => h.RechazadoEn).HasColumnName("rechazado_en");
        builder.Property(h => h.CreadoPor).HasColumnName("creado_por");
        builder.Property(h => h.CreadoEn).HasColumnName("creado_en");
        builder.Property(h => h.ActualizadoEn).HasColumnName("actualizado_en");

        builder.Navigation(h => h.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(h => h.Historial, hist =>
        {
            hist.ToTable("rrhh_horas_extras_historial");
            hist.WithOwner().HasForeignKey("horas_extra_id");

            hist.HasKey(x => x.Id);
            hist.Property(x => x.Id).HasColumnName("id");
            hist.Property(x => x.Accion).HasColumnName("accion").HasMaxLength(50).IsRequired();
            hist.Property(x => x.EstadoAnterior).HasColumnName("estado_anterior").HasConversion<string>().HasMaxLength(20);
            hist.Property(x => x.EstadoNuevo).HasColumnName("estado_nuevo").HasConversion<string>().HasMaxLength(20).IsRequired();
            hist.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            hist.Property(x => x.OcurridoEn).HasColumnName("ocurrido_en");
            hist.Property(x => x.Detalle).HasColumnName("detalle").HasMaxLength(500);
        });

        builder.HasIndex(h => h.FuncionarioId);
        builder.HasIndex(h => h.Estado);
        builder.HasIndex(h => h.Fecha);
        builder.HasIndex(h => new { h.FuncionarioId, h.Estado });
    }
}
