using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Archivadores.Commands;

public record CrearArchivadorCommand(
    int Anio,
    int Mes,
    string Caja,
    string? Descripcion = null) : IRequest<Guid>;

public class CrearArchivadorValidator : AbstractValidator<CrearArchivadorCommand>
{
    public CrearArchivadorValidator()
    {
        RuleFor(x => x.Anio)
            .InclusiveBetween(1900, 2100)
            .WithMessage("El año debe estar entre 1900 y 2100.");

        RuleFor(x => x.Mes)
            .InclusiveBetween(1, 12)
            .WithMessage("El mes debe estar entre 1 y 12.");

        RuleFor(x => x.Caja)
            .NotEmpty()
            .WithMessage("La caja es obligatoria.");
    }
}

public class CrearArchivadorHandler : IRequestHandler<CrearArchivadorCommand, Guid>
{
    private readonly IArchivadorRepository _repo;

    public CrearArchivadorHandler(IArchivadorRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CrearArchivadorCommand cmd, CancellationToken ct)
    {
        var archivador = Archivador.Crear(
            Guid.NewGuid(),
            cmd.Anio,
            cmd.Mes,
            cmd.Caja,
            cmd.Descripcion);

        await _repo.SaveAsync(archivador, ct);

        return archivador.Id;
    }
}
