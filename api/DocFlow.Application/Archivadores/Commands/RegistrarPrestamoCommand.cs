using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Archivadores.Commands;

public record RegistrarPrestamoCommand(
    Guid ArchivadorId,
    Guid UsuarioId,
    string? Observacion = null) : IRequest<Guid>;

public class RegistrarPrestamoValidator : AbstractValidator<RegistrarPrestamoCommand>
{
    public RegistrarPrestamoValidator()
    {
        RuleFor(x => x.ArchivadorId).NotEmpty().WithMessage("El archivador es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class RegistrarPrestamoHandler : IRequestHandler<RegistrarPrestamoCommand, Guid>
{
    private readonly IArchivadorRepository _repo;
    private readonly ICatalogosRepository _catalogos;

    public RegistrarPrestamoHandler(IArchivadorRepository repo, ICatalogosRepository catalogos)
    {
        _repo = repo;
        _catalogos = catalogos;
    }

    public async Task<Guid> Handle(RegistrarPrestamoCommand cmd, CancellationToken ct)
    {
        // Validar que el archivador existe
        var archivador = await _repo.GetByIdAsync(cmd.ArchivadorId, ct)
            ?? throw new KeyNotFoundException($"Archivador {cmd.ArchivadorId} no encontrado.");

        // Validar que el archivador esté Activo
        if (archivador.Estado != Domain.Enums.EstadoArchivador.Activo)
            throw new ValidationException($"El archivador no está disponible (estado: {archivador.Estado}).");

        // Validar que el usuario existe y está activo
        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        if (!usuarios.Any(u => u.Id == cmd.UsuarioId))
            throw new KeyNotFoundException($"Usuario {cmd.UsuarioId} no encontrado o inactivo.");

        // Validar que no hay préstamo activo
        var prestamoActivo = await _repo.GetPrestamoActivoAsync(cmd.ArchivadorId, ct);
        if (prestamoActivo != null)
            throw new ValidationException($"El archivador ya tiene un préstamo activo (PrestamoId: {prestamoActivo.Id}).");

        // Transición de estado: Activo → EnPrestamo
        archivador.Prestar();

        // Registrar préstamo
        var prestamo = Prestamo.Crear(cmd.ArchivadorId, cmd.UsuarioId, cmd.Observacion);

        await _repo.SaveAsync(archivador, ct);
        await _repo.AddPrestamoAsync(prestamo, ct);

        return prestamo.Id;
    }
}
