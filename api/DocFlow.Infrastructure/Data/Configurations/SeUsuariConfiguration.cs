using DocFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

    public class SeUsuariConfiguration : IEntityTypeConfiguration<SeUsuari>
    {
        public void Configure(EntityTypeBuilder<SeUsuari> builder)
        {
        builder.ToTable("seusuari");
        builder.HasKey(x => x.UsuarioId);

        builder.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        builder.Property(x => x.Usucod).HasColumnName("usucod").HasMaxLength(25).IsRequired();
        builder.Property(x => x.RolId).HasColumnName("rol_id");
        builder.Property(x => x.DepartamentoId).HasColumnName("departamento_id");
        builder.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(256).IsRequired();
        builder.Property(x => x.RefreshTokenHash).HasColumnName("refresh_token_hash").HasMaxLength(64);
        builder.Property(x => x.RefreshTokenExpiry).HasColumnName("refresh_token_expiry");
        builder.Property(x => x.AuthSessionVersion).HasColumnName("auth_session_version").HasDefaultValue(0);
        builder.Property(x => x.MfaEnabled).HasColumnName("mfa_enabled").HasDefaultValue(false);
        builder.Property(x => x.MfaSecretKey).HasColumnName("mfa_secret_key").HasMaxLength(256);
        builder.Property(x => x.ClaveUnicaId).HasColumnName("claveunica_id").HasMaxLength(256);
        builder.Property(x => x.EstadoCuenta).HasColumnName("estado_cuenta").HasDefaultValue(true);
        builder.Property(x => x.IntentosFallidos).HasColumnName("intentos_fallidos").HasDefaultValue(0);
        builder.Property(x => x.BloqueadoHasta).HasColumnName("bloqueado_hasta");
        builder.Property(x => x.UltimoAcceso).HasColumnName("ultimo_acceso");
        builder.Property(x => x.CreadoEn).HasColumnName("creado_en");
        builder.Property(x => x.ActualizadoEn).HasColumnName("actualizado_en");

        builder.HasOne(x => x.Personal)
               .WithOne(x => x.Cuenta)
               .HasForeignKey<SeUsuari>(x => x.Usucod)
               .HasPrincipalKey<SePersonal>(x => x.Usucod)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Rol)
               .WithMany(x => x.Usuarios)
               .HasForeignKey(x => x.RolId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Departamento)
               .WithMany(x => x.Usuarios)
               .HasForeignKey(x => x.DepartamentoId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.Usucod).IsUnique();
        builder.HasIndex(x => x.RolId);
        builder.HasIndex(x => x.DepartamentoId);
    }
}
