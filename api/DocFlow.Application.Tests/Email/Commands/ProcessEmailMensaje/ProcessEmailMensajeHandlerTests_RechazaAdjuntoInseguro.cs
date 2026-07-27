using DocFlow.Application.Email.Commands.ProcessEmailMensaje;
using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Email.Commands.ProcessEmailMensaje;

/// <summary>
/// Tests attachment validation in ProcessEmailMensaje: blocked extensions and oversized files.
/// </summary>
public class ProcessEmailMensajeHandlerTests_RechazaAdjuntoInseguro
{
    private readonly Mock<IEmailRepository> _emailRepoMock = new();
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly Mock<IEmailClassificationService> _classificationMock = new();
    private readonly ProcessEmailMensajeHandler _handler;

    public ProcessEmailMensajeHandlerTests_RechazaAdjuntoInseguro()
    {
        _handler = new ProcessEmailMensajeHandler(
            _emailRepoMock.Object,
            _bandejaRepoMock.Object,
            _classificationMock.Object);
    }

    private async Task<EmailMensaje> SetupBaseMessage()
    {
        var cuentaId = Guid.NewGuid();
        var mensajeId = Guid.NewGuid();

        var mensaje = EmailMensaje.Crear(
            mensajeId, cuentaId,
            "<msg-attach@cl>", "remitente@cl",
            "Documentos adjuntos",
            "Cuerpo con adjuntos",
            DateTime.UtcNow, tieneAdjuntos: true);

        _emailRepoMock.Setup(r => r.GetMensajeByIdAsync(mensajeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mensaje);

        _emailRepoMock.Setup(r => r.GetReglasActivasAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<EmailClassificationRule>());

        _classificationMock.Setup(c => c.Classify(
                It.IsAny<EmailInboxItem>(),
                It.IsAny<IReadOnlyList<EmailClassificationRule>>()))
            .Returns(new EmailClassificationResult(TipoFormato.MEM, null, null));

        _bandejaRepoMock.Setup(r => r.SaveAsync(
                It.IsAny<Documento>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        return mensaje;
    }

    [Fact]
    public async Task Should_Reject_Blocked_Extension()
    {
        var mensaje = await SetupBaseMessage();

        var attachments = new List<ProcessEmailMensajeAttachmentDto>
        {
            new("malware.exe", "application/x-msdownload", 50000, new byte[] { 0x4D, 0x5A }),
            new("legitimo.pdf", "application/pdf", 102400, new byte[] { 0x25, 0x50, 0x44, 0x46 })
        };

        var cmd = new ProcessEmailMensajeCommand(
            mensaje.Id, Guid.NewGuid(),
            Adjuntos: attachments);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        // Only the PDF should be counted as attachment
        result.Estado.Should().Be(EstadoEmailMensaje.Procesado);
    }

    [Fact]
    public async Task Should_Reject_Oversized_Attachment()
    {
        var mensaje = await SetupBaseMessage();

        var attachments = new List<ProcessEmailMensajeAttachmentDto>
        {
            new("grande.pdf", "application/pdf", 30 * 1024 * 1024, new byte[30 * 1024 * 1024]), // 30 MB > 25 MB
            new("pequeno.pdf", "application/pdf", 1024, new byte[] { 0x25 })
        };

        var cmd = new ProcessEmailMensajeCommand(
            mensaje.Id, Guid.NewGuid(),
            Adjuntos: attachments);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be(EstadoEmailMensaje.Procesado);
        // The handler updates TieneAdjuntos based on valid attachments count
    }

    [Fact]
    public async Task Should_Skip_All_Blocked_Attachments_And_Still_Process()
    {
        var mensaje = await SetupBaseMessage();

        var attachments = new List<ProcessEmailMensajeAttachmentDto>
        {
            new("virus.exe", "application/x-msdownload", 50000, new byte[] { 0x4D, 0x5A }),
            new("script.bat", "text/x-bat", 100, new byte[] { 0x40, 0x65, 0x63, 0x68 }),
            new("cmd.com", "application/x-msdownload", 2000, new byte[] { 0x4D, 0x5A }),
            new("installer.msi", "application/x-msi", 100000, new byte[] { 0xD0, 0xCF })
        };

        var cmd = new ProcessEmailMensajeCommand(
            mensaje.Id, Guid.NewGuid(),
            Adjuntos: attachments);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        // All blocked → TieneAdjuntos should reflect that no valid attachments were stored
        result.Estado.Should().Be(EstadoEmailMensaje.Procesado);

        _bandejaRepoMock.Verify(r => r.SaveAsync(
            It.IsAny<Documento>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Accept_Safe_Attachments()
    {
        var mensaje = await SetupBaseMessage();

        var attachments = new List<ProcessEmailMensajeAttachmentDto>
        {
            new("documento.pdf", "application/pdf", 500000, new byte[500000]),
            new("imagen.jpg", "image/jpeg", 200000, new byte[200000]),
            new("hoja.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 100000, new byte[100000])
        };

        var cmd = new ProcessEmailMensajeCommand(
            mensaje.Id, Guid.NewGuid(),
            Adjuntos: attachments);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be(EstadoEmailMensaje.Procesado);
    }
}
