using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class TareaRespuestaConfiguration : IEntityTypeConfiguration<TareaRespuesta>
{
    public void Configure(EntityTypeBuilder<TareaRespuesta> builder)
    {
        builder.ToTable("tarea_respuestas");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.TareaId).HasColumnName("tarea_id");
        builder.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        builder.Property(x => x.Texto).HasColumnName("texto").HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Completa).HasColumnName("completa");
        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .HasConversion(v => ToUtc(v), v => ToUtc(v));

        builder.HasIndex(x => x.TareaId);
        builder.HasIndex(x => x.UsuarioId);

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Tarea)
            .WithMany(t => t.Respuestas)
            .HasForeignKey(x => x.TareaId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static DateTime ToUtc(DateTime value)
        => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        };
}
