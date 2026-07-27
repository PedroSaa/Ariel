using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Commands.RestoreVersion;

public record RestoreVersionCommand(
    Guid DocumentoOnlineId,
    int VersionNumero,
    Guid UsuarioId) : IRequest<RestoreResultDto>;

public class RestoreVersionValidator : AbstractValidator<RestoreVersionCommand>
{
    public RestoreVersionValidator()
    {
        RuleFor(x => x.DocumentoOnlineId).NotEmpty().WithMessage("El DocumentoOnlineId es obligatorio.");
        RuleFor(x => x.VersionNumero).GreaterThan(0).WithMessage("El número de versión debe ser mayor a 0.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El UsuarioId es obligatorio.");
    }
}

public class RestoreVersionHandler : IRequestHandler<RestoreVersionCommand, RestoreResultDto>
{
    private readonly IDocumentoOnlineRepository _repo;

    public RestoreVersionHandler(IDocumentoOnlineRepository repo) => _repo = repo;

    public async Task<RestoreResultDto> Handle(RestoreVersionCommand cmd, CancellationToken ct)
    {
        // 1. Cargar DocumentoOnline con versiones
        var documentoOnline = await _repo.GetByIdAsync(cmd.DocumentoOnlineId, ct)
            ?? throw new KeyNotFoundException($"DocumentoOnline {cmd.DocumentoOnlineId} no encontrado.");

        if (documentoOnline.ContenidoEstado == Domain.Enums.EstadoDocumentoOnline.Borrador)
            throw new InvalidOperationException(
                "No se puede restaurar una versión porque el documento ya está en estado Borrador.");

        // 2. Buscar la versión solicitada
        var version = documentoOnline.Versiones
            .FirstOrDefault(v => v.VersionNumero == cmd.VersionNumero)
            ?? throw new KeyNotFoundException(
                $"Versión {cmd.VersionNumero} no encontrada para DocumentoOnline {cmd.DocumentoOnlineId}.");

        // 3. Verificar que el archivo .docx de la versión existe en disco
        if (!File.Exists(version.ContenidoRuta))
            throw new InvalidOperationException(
                $"El archivo de la versión {cmd.VersionNumero} no se encuentra en el disco.");

        // 4. Copiar el .docx de la versión restaurada sobre el archivo activo actual
        var versionActualPath = documentoOnline.Versiones
            .FirstOrDefault(v => v.VersionNumero == documentoOnline.VersionActual)
            ?.ContenidoRuta;

        if (!string.IsNullOrEmpty(versionActualPath) && File.Exists(versionActualPath))
        {
            File.Copy(version.ContenidoRuta, versionActualPath, overwrite: true);
        }

        // 5. Crear nueva versión que refleja la restauración (copia del contenido restaurado)
        var nuevoNumeroVersion = documentoOnline.VersionActual + 1;
        var nuevaVersion = Domain.Entities.VersionDocumentoOnline.Crear(
            cmd.DocumentoOnlineId,
            nuevoNumeroVersion,
            version.ContenidoRuta,
            version.TamanoBytes,
            cmd.UsuarioId);

        await _repo.AddVersionAsync(nuevaVersion, ct);

        // 6. Restaurar estado del DocumentoOnline
        documentoOnline.Restaurar();
        await _repo.SaveAsync(documentoOnline, ct);

        return new RestoreResultDto
        {
            Success = true,
            VersionRestaurada = cmd.VersionNumero,
        };
    }
}
