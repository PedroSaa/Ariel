using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
{
    public void Configure(EntityTypeBuilder<Documento> builder)
    {
        builder.ToTable("documentos");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.Correlativo).HasColumnName("correlativo");
        builder.Property(d => d.Numero).HasColumnName("numero").HasMaxLength(50).IsRequired();
        builder.Property(d => d.FechaDocumento).HasColumnName("fecha_documento");
        builder.Property(d => d.Formato).HasColumnName("formato").HasConversion<string>().HasMaxLength(10);
        builder.Property(d => d.Remitente).HasColumnName("remitente").HasMaxLength(200);
        builder.Property(d => d.Materia).HasColumnName("materia").HasMaxLength(500);
        builder.Property(d => d.Prioridad).HasColumnName("prioridad").HasMaxLength(10);
        builder.Property(d => d.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.Destacado).HasColumnName("destacado");
        builder.Property(d => d.EstaEliminado).HasColumnName("esta_eliminado");
        builder.Property(d => d.FechaIngreso).HasColumnName("fecha_ingreso");
        builder.Property(d => d.FechaRecepcion).HasColumnName("fecha_recepcion");
        builder.Property(d => d.FechaEnvio).HasColumnName("fecha_envio");
        builder.Property(d => d.FechaExpiracion).HasColumnName("fecha_expiracion");
        builder.Property(d => d.Tema).HasColumnName("tema").HasMaxLength(2000);
        builder.Property(d => d.Categoria).HasColumnName("categoria").HasMaxLength(100);
        builder.Property(d => d.SubCategoria).HasColumnName("sub_categoria").HasMaxLength(100);
        builder.Property(d => d.Clasificacion).HasColumnName("clasificacion").HasMaxLength(100);
        builder.Property(d => d.FormaEnvio).HasColumnName("forma_envio").HasMaxLength(200);
        builder.Property(d => d.CreadoEn).HasColumnName("creado_en");
        builder.Property(d => d.ActualizadoEn).HasColumnName("actualizado_en");
        builder.Property(d => d.CreadoPor).HasColumnName("creado_por");
        builder.Property(d => d.EsExterno).HasColumnName("es_externo").HasDefaultValue(true);
        builder.Property(d => d.DestinatarioId).HasColumnName("destinatario_id");
        builder.Property(d => d.DepartamentoDestinoId).HasColumnName("departamento_destino_id");
        builder.Property(d => d.DepartamentoOriginadorId).HasColumnName("departamento_originador_id");
        builder.Property(d => d.ResponsableId).HasColumnName("responsable_id");

        // Indicadores — no persistidos, ignorados (se calculan via join en el repo)
        builder.Ignore(d => d.TieneTareas);
        builder.Ignore(d => d.TieneImagen);
        builder.Ignore(d => d.TieneAdjuntos);
        builder.Ignore(d => d.TieneReferencias);
        builder.Ignore(d => d.TieneObservaciones);
        builder.Ignore(d => d.TieneFirma);
        builder.Ignore(d => d.TieneDocumentoOnline);
        builder.Ignore(d => d.DocumentoOnlineId);

        // Soft delete — filtro global
        builder.HasQueryFilter(d => !d.EstaEliminado);

        builder.HasOne(d => d.Destinatario)
               .WithMany()
               .HasForeignKey(d => d.DestinatarioId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(d => d.Creador)
               .WithMany()
               .HasForeignKey(d => d.CreadoPor)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.DepartamentoDestino)
               .WithMany()
               .HasForeignKey(d => d.DepartamentoDestinoId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(d => d.DepartamentoOriginador)
               .WithMany()
               .HasForeignKey(d => d.DepartamentoOriginadorId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(d => d.Responsable)
               .WithMany()
               .HasForeignKey(d => d.ResponsableId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(d => d.Movimientos)
               .WithOne(m => m.Documento)
               .HasForeignKey(m => m.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Tareas)
               .WithOne(t => t.Documento)
               .HasForeignKey(t => t.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Adjuntos)
               .WithOne(a => a.Documento)
               .HasForeignKey(a => a.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Referencias)
               .WithOne(r => r.Documento)
               .HasForeignKey(r => r.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Observaciones)
               .WithOne(o => o.Documento)
               .HasForeignKey(o => o.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => d.Correlativo).IsUnique();
        builder.HasIndex(d => d.DestinatarioId);
        builder.HasIndex(d => d.DepartamentoOriginadorId);
        builder.HasIndex(d => d.ResponsableId);
        builder.HasIndex(d => d.Estado);
        builder.HasIndex(d => d.FechaDocumento);
    }
}
