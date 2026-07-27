using DocFlow.Application.Admin.Usuarios.DTOs;
using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Domain.Entities;

namespace DocFlow.Application.Common.Mappings;

public static class UsuarioSplitMapper
{
    public static UsuarioAdminDto ToAdminDto(
        this SeUsuari usuario,
        bool esCuentaPropia = false,
        bool esUltimoAdminActivo = false)
        => new(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Email,
            usuario.RolNombre,
            usuario.DepartamentoId,
            usuario.DepartamentoNombre == string.Empty ? null : usuario.DepartamentoNombre,
            usuario.Activo,
            usuario.Personal?.CreadoEn ?? usuario.CreadoEn,
            usuario.Rut,
            usuario.RolId?.ToString(),
            esCuentaPropia,
            esUltimoAdminActivo,
            usuario.Usucod,
            usuario.Personal?.Nombres,
            usuario.Personal?.ApellidoPaterno,
            usuario.Personal?.ApellidoMaterno,
            usuario.Personal?.Telefono,
            usuario.Personal?.Direccion);

    public static UsuarioResumenDto ToResumenDto(this SeUsuari usuario)
        => new(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Email,
            usuario.RolNombre,
            usuario.DepartamentoId,
            usuario.Usucod);

    public static string BuildUsucodBase(string email)
    {
        var localPart = email.Split('@', 2)[0].Trim().ToLowerInvariant();
        return string.IsNullOrWhiteSpace(localPart) ? "usuario" : localPart;
    }

    public static string TruncateUsucod(string value, int maxLength = 25)
        => value.Length <= maxLength ? value : value[..maxLength];

    public static string BuildUsucodCandidate(string email, int suffix = 0, int maxLength = 25)
    {
        var baseUsucod = BuildUsucodBase(email);
        if (suffix <= 0)
            return TruncateUsucod(baseUsucod, maxLength);

        var suffixText = suffix.ToString();
        var baseLength = Math.Max(maxLength - suffixText.Length, 0);
        return TruncateUsucod(baseUsucod, baseLength) + suffixText;
    }
}
