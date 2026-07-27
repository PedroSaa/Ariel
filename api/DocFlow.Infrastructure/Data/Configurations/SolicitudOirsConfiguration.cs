using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class SolicitudOirsConfiguration : IEntityTypeConfiguration<SolicitudOirs>
{
    public void Configure(EntityTypeBuilder<SolicitudOirs> builder)
    {
        builder.ToTable("solicitudes_oirs");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Materia).HasColumnName("materia").HasMaxLength(500).IsRequired();
        builder.Property(s => s.Descripcion).HasColumnName("descripcion").HasMaxLength(2000);
        builder.Property(s => s.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(s => s.UnidadDestino).HasColumnName("unidad_destino").HasMaxLength(200);
        builder.Property(s => s.ObservacionDerivacion).HasColumnName("observacion_derivacion").HasMaxLength(1000);
        builder.Property(s => s.RespuestaOficial).HasColumnName("respuesta_oficial").HasMaxLength(2000);
        builder.Property(s => s.ReferenciaDocumentoRespuesta).HasColumnName("referencia_documento_respuesta").HasMaxLength(200);
        builder.Property(s => s.CreadoPor).HasColumnName("creado_por").IsRequired();
        builder.Property(s => s.CreadoEn).HasColumnName("creado_en").IsRequired();
        builder.Property(s => s.ActualizadoEn).HasColumnName("actualizado_en").IsRequired();
        builder.Property(s => s.DerivadoPor).HasColumnName("derivado_por");
        builder.Property(s => s.DerivadoEn).HasColumnName("derivado_en");
        builder.Property(s => s.RespondidoPor).HasColumnName("respondido_por");
        builder.Property(s => s.RespondidoEn).HasColumnName("respondido_en");
        builder.Property(s => s.CerradoPor).HasColumnName("cerrado_por");
        builder.Property(s => s.CerradoEn).HasColumnName("cerrado_en");

        builder.Navigation(s => s.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(s => s.Respuestas).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsOne(s => s.CodigoSeguimiento, codigo =>
        {
            codigo.Property(c => c.Anio).HasColumnName("codigo_seguimiento_anio");
            codigo.Property(c => c.Secuencia).HasColumnName("codigo_seguimiento_secuencia");
            codigo.HasIndex(c => new { c.Anio, c.Secuencia }).IsUnique();
        });

        builder.OwnsOne(s => s.Solicitante, solicitante =>
        {
            solicitante.Property(v => v.Nombre).HasColumnName("solicitante_nombre").HasMaxLength(200).IsRequired();
            solicitante.Property(v => v.Email).HasColumnName("solicitante_email").HasMaxLength(200);
            solicitante.Property(v => v.Telefono).HasColumnName("solicitante_telefono").HasMaxLength(50);
        });

        builder.OwnsMany(s => s.Historial, historial =>
        {
            historial.ToTable("oirs_historial");
            historial.WithOwner().HasForeignKey("solicitud_oirs_id");

            historial.HasKey(h => h.Id);
            historial.Property(h => h.Id).HasColumnName("id");
            historial.Property(h => h.Accion).HasColumnName("accion").HasMaxLength(50).IsRequired();
            historial.Property(h => h.EstadoAnterior).HasColumnName("estado_anterior").HasConversion<string>().HasMaxLength(20);
            historial.Property(h => h.EstadoNuevo).HasColumnName("estado_nuevo").HasConversion<string>().HasMaxLength(20).IsRequired();
            historial.Property(h => h.UsuarioId).HasColumnName("usuario_id").IsRequired();
            historial.Property(h => h.OcurridoEn).HasColumnName("ocurrido_en").IsRequired();
            historial.Property(h => h.Detalle).HasColumnName("detalle").HasMaxLength(1000);

            historial.HasIndex("solicitud_oirs_id", nameof(SolicitudOirsHistorialEntry.OcurridoEn));
        });

        builder.OwnsMany(s => s.Respuestas, respuestas =>
        {
            respuestas.ToTable("oirs_respuestas");
            respuestas.WithOwner().HasForeignKey("solicitud_oirs_id");

            respuestas.HasKey(r => r.Id);
            respuestas.Property(r => r.Id).HasColumnName("id");
            respuestas.Property(r => r.TextoRespuesta).HasColumnName("texto_respuesta").HasMaxLength(2000).IsRequired();
            respuestas.Property(r => r.ReferenciaDocumento).HasColumnName("referencia_documento").HasMaxLength(200);
            respuestas.Property(r => r.UsuarioId).HasColumnName("usuario_id").IsRequired();
            respuestas.Property(r => r.RegistradaEn).HasColumnName("registrada_en").IsRequired();

            respuestas.HasIndex("solicitud_oirs_id", nameof(SolicitudOirsRespuestaEntry.RegistradaEn));
        });

        builder.HasIndex(s => s.Estado);
        builder.HasIndex(s => s.CreadoEn);
        builder.HasIndex(s => s.UnidadDestino);
        builder.HasIndex(s => s.Materia);
    }
}
