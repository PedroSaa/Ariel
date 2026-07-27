using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("facturas");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.ProveedorId).HasColumnName("proveedor_id");
        builder.Property(f => f.ProveedorNombre).HasColumnName("proveedor_nombre").HasMaxLength(200).IsRequired();
        builder.Property(f => f.Folio).HasColumnName("folio");
        builder.Property(f => f.TipoDte).HasColumnName("tipo_dte");
        builder.Property(f => f.MontoTotal).HasColumnName("monto_total").HasPrecision(18, 2);
        builder.Property(f => f.FechaEmision).HasColumnName("fecha_emision");
        builder.Property(f => f.FechaRecepcion).HasColumnName("fecha_recepcion");
        builder.Property(f => f.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(f => f.ValidacionResultado).HasColumnName("validacion_resultado").HasMaxLength(500);
        builder.Property(f => f.ValidadoEn).HasColumnName("validado_en");
        builder.Property(f => f.ValidadoPor).HasColumnName("validado_por");
        builder.Property(f => f.AprobadoEn).HasColumnName("aprobado_en");
        builder.Property(f => f.AprobadoPor).HasColumnName("aprobado_por");
        builder.Property(f => f.RechazadoEn).HasColumnName("rechazado_en");
        builder.Property(f => f.RechazadoPor).HasColumnName("rechazado_por");
        builder.Property(f => f.MotivoRechazo).HasColumnName("motivo_rechazo").HasMaxLength(500);
        builder.Property(f => f.FechaPago).HasColumnName("fecha_pago");
        builder.Property(f => f.PagadoEn).HasColumnName("pagado_en");
        builder.Property(f => f.PagadoPor).HasColumnName("pagado_por");
        builder.Property(f => f.ExpedienteId).HasColumnName("expediente_id");
        builder.Property(f => f.ContratoReferencia).HasColumnName("contrato_referencia").HasMaxLength(100);
        builder.Property(f => f.CreadoEn).HasColumnName("creado_en");
        builder.Property(f => f.ActualizadoEn).HasColumnName("actualizado_en");
        builder.Property(f => f.CreadoPor).HasColumnName("creado_por");

        builder.OwnsOne(f => f.ProveedorRut, rut =>
        {
            rut.Property(r => r.Numero).HasColumnName("proveedor_rut_numero");
            rut.Property(r => r.DigitoVerificador).HasColumnName("proveedor_rut_digito_verificador").HasMaxLength(1);
        });

        builder.Navigation(f => f.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(f => f.Historial, historial =>
        {
            historial.ToTable("factura_historial");
            historial.WithOwner().HasForeignKey("factura_id");

            historial.HasKey(h => h.Id);
            historial.Property(h => h.Id).HasColumnName("id");
            historial.Property(h => h.Accion).HasColumnName("accion").HasMaxLength(50).IsRequired();
            historial.Property(h => h.EstadoAnterior).HasColumnName("estado_anterior").HasConversion<string>().HasMaxLength(20);
            historial.Property(h => h.EstadoNuevo).HasColumnName("estado_nuevo").HasConversion<string>().HasMaxLength(20).IsRequired();
            historial.Property(h => h.UsuarioId).HasColumnName("usuario_id");
            historial.Property(h => h.OcurridoEn).HasColumnName("ocurrido_en");
            historial.Property(h => h.Detalle).HasColumnName("detalle").HasMaxLength(500);
        });

        builder.HasIndex(f => new { f.ProveedorId, f.TipoDte, f.Folio })
            .IsUnique();

        builder.HasIndex(f => f.Estado);
        builder.HasIndex(f => f.FechaRecepcion);
        builder.HasIndex(f => f.ProveedorNombre);
        builder.HasIndex(f => f.ExpedienteId);
    }
}
