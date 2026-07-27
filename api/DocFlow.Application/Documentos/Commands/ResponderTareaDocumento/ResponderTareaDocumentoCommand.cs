using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Commands.ResponderTareaDocumento;

public record ResponderTareaDocumentoCommand(
    Guid DocumentoId,
    Guid TareaId,
    Guid UsuarioId,
    string Respuesta,
    bool Completar) : IRequest;

public class ResponderTareaDocumentoValidator : AbstractValidator<ResponderTareaDocumentoCommand>
{
    public ResponderTareaDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.TareaId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Respuesta).NotEmpty().WithMessage("El avance es obligatorio.");
    }
}

public class ResponderTareaDocumentoHandler : IRequestHandler<ResponderTareaDocumentoCommand>
{
    private readonly IDocumentoRepository _repo;

    public ResponderTareaDocumentoHandler(IDocumentoRepository repo) => _repo = repo;

    public async Task Handle(ResponderTareaDocumentoCommand cmd, CancellationToken ct)
    {
        var usuario = await _repo.GetUsuarioByIdAsync(cmd.UsuarioId, ct)
            ?? throw new UnauthorizedAccessException("El usuario actual no existe o no está activo.");

        await _repo.RegistrarRespuestaTareaAsync(cmd.DocumentoId, cmd.TareaId, usuario.Id, cmd.Respuesta, cmd.Completar, ct);
    }
}
