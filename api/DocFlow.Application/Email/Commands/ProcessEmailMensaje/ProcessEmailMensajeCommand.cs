using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Commands.ProcessEmailMensaje;

/// <summary>
/// Converts an EmailMensaje to a Documento + Observacion + Adjuntos.
/// Uses IEmailClassificationService for format detection and MEMO fallback.
/// Validates attachment size and extension before creating Adjunto records.
/// </summary>
public record ProcessEmailMensajeCommand(
    Guid MensajeId,
    Guid UsuarioId,
    Guid? DestinatarioId = null,
    Guid? DepartamentoDestinoId = null,
    IReadOnlyList<ProcessEmailMensajeAttachmentDto>? Adjuntos = null
) : IRequest<EmailMensajeDto>;

public class ProcessEmailMensajeCommandValidator : AbstractValidator<ProcessEmailMensajeCommand>
{
    public ProcessEmailMensajeCommandValidator()
    {
        RuleFor(x => x.MensajeId).NotEmpty()
            .WithMessage("El Id del mensaje email es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty()
            .WithMessage("El usuario que procesa es obligatorio.");
    }
}

public class ProcessEmailMensajeHandler : IRequestHandler<ProcessEmailMensajeCommand, EmailMensajeDto>
{
    // Default attachment validation limits (should come from configuration in production)
    private const long MaxBytes = 25 * 1024 * 1024; // 25 MB
    private static readonly HashSet<string> BlockedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".exe", ".bat", ".cmd", ".com", ".msi", ".scr", ".vbs", ".ps1"
    };

    private readonly IEmailRepository _emailRepo;
    private readonly IBandejaRepository _bandejaRepo;
    private readonly IEmailClassificationService _classificationService;

    public ProcessEmailMensajeHandler(
        IEmailRepository emailRepo,
        IBandejaRepository bandejaRepo,
        IEmailClassificationService classificationService)
    {
        _emailRepo = emailRepo;
        _bandejaRepo = bandejaRepo;
        _classificationService = classificationService;
    }

    public async Task<EmailMensajeDto> Handle(
        ProcessEmailMensajeCommand cmd,
        CancellationToken ct)
    {
        var mensaje = await _emailRepo.GetMensajeByIdAsync(cmd.MensajeId, ct)
            ?? throw new KeyNotFoundException($"Mensaje email {cmd.MensajeId} no encontrado.");

        if (mensaje.Estado != EstadoEmailMensaje.Pendiente)
            throw new InvalidOperationException(
                $"El mensaje email '{mensaje.MessageId}' no está en estado Pendiente (actual: {mensaje.Estado}).");

        // Get classification rules and classify
        var reglas = await _emailRepo.GetReglasActivasAsync(mensaje.CuentaId, ct);

        // Reconstruct an EmailInboxItem for classification
        var inboxItem = new EmailInboxItem(
            mensaje.MessageId,
            mensaje.Remitente,
            mensaje.Asunto,
            mensaje.BodyPreview,
            mensaje.RecibidoEn,
            mensaje.TieneAdjuntos,
            []); // Raw attachment bytes not needed for classification

        var clasificacion = _classificationService.Classify(inboxItem, reglas);
        var fechaActual = DateTime.UtcNow;

        // Update message classification
        mensaje.Clasificar(clasificacion.Formato, clasificacion.DepartamentoDestinoId);

        // Create Documento from the email
        var documento = Documento.Crear(
            Guid.NewGuid(),
            correlativo: 0,
            numero: mensaje.MessageId,
            fechaDocumento: DateOnly.FromDateTime(fechaActual),
            formato: clasificacion.Formato,
            remitente: mensaje.Remitente,
            materia: mensaje.Asunto,
            creadoPor: cmd.UsuarioId,
            destinatarioId: cmd.DestinatarioId,
            departamentoDestinoId: cmd.DepartamentoDestinoId ?? clasificacion.DepartamentoDestinoId,
            esExterno: true);

        await _bandejaRepo.SaveAsync(documento, ct);

        // Create Observacion with body preview
        var observacion = Observacion.Crear(documento.Id, cmd.UsuarioId, mensaje.BodyPreview);

        // Process attachments with validation
        var adjuntosValidos = new List<Adjunto>();
        if (cmd.Adjuntos is { Count: > 0 })
        {
            foreach (var adj in cmd.Adjuntos)
            {
                if (!EsExtensionPermitida(adj.FileName))
                    continue; // Skip blocked extensions

                if (adj.SizeBytes > MaxBytes)
                    continue; // Skip oversized files

                var extension = Path.GetExtension(adj.FileName)?.TrimStart('.') ?? "bin";
                var url = $"emails/{mensaje.CuentaId}/{mensaje.Id}/{Guid.NewGuid()}.{extension}";

                var adjunto = Adjunto.Crear(
                    documento.Id,
                    adj.FileName,
                    url,
                    adj.SizeBytes,
                    adj.Content);

                adjuntosValidos.Add(adjunto);
            }
        }

        // Mark message as processed
        mensaje.MarcarProcesado(documento.Id);
        await _emailRepo.UpdateMensajeAsync(mensaje, ct);

        return new EmailMensajeDto(
            mensaje.Id,
            mensaje.CuentaId,
            mensaje.MessageId,
            mensaje.Remitente,
            mensaje.Asunto,
            mensaje.BodyPreview,
            mensaje.RecibidoEn,
            adjuntosValidos.Count > 0,
            mensaje.Estado,
            mensaje.FormatoClasificado,
            mensaje.DepartamentoDestinoId,
            mensaje.DocumentoId,
            mensaje.ErrorMensaje,
            mensaje.CreadoEn);
    }

    private static bool EsExtensionPermitida(string fileName)
    {
        var ext = Path.GetExtension(fileName);
        return !string.IsNullOrEmpty(ext) && !BlockedExtensions.Contains(ext);
    }
}
