using DocFlow.Application.Email.Commands.ProcessEmailMensaje;
using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Email.Commands.ProcessEmailMensaje;

public class ProcessEmailMensajeHandlerTests
{
    private readonly Mock<IEmailRepository> _emailRepoMock = new();
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly Mock<IEmailClassificationService> _classificationMock = new();
    private readonly ProcessEmailMensajeHandler _handler;

    public ProcessEmailMensajeHandlerTests()
    {
        _handler = new ProcessEmailMensajeHandler(
            _emailRepoMock.Object,
            _bandejaRepoMock.Object,
            _classificationMock.Object);
    }

    [Fact]
    public async Task Should_Create_Documento_Observacion_And_Adjuntos_With_Memo_Fallback()
    {
        var cuentaId = Guid.NewGuid();
        var mensajeId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        var mensaje = EmailMensaje.Crear(
            mensajeId, cuentaId,
            "<msg-001@cl>", "remitente@cl",
            "Solicitud de información",
            "Cuerpo del mensaje con detalle",
            DateTime.UtcNow.AddHours(-2),
            tieneAdjuntos: true);

        _emailRepoMock.Setup(r => r.GetMensajeByIdAsync(mensajeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mensaje);

        // No classification rules → fallback to MEMO
        _emailRepoMock.Setup(r => r.GetReglasActivasAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<EmailClassificationRule>());

        _classificationMock.Setup(c => c.Classify(
                It.IsAny<EmailInboxItem>(),
                It.Is<List<EmailClassificationRule>>(r => r.Count == 0)))
            .Returns(new EmailClassificationResult(TipoFormato.MEM, null, null));

        Documento? savedDocumento = null;
        _bandejaRepoMock.Setup(r => r.SaveAsync(
                It.IsAny<Documento>(), It.IsAny<CancellationToken>()))
            .Callback<Documento, CancellationToken>((doc, _) => savedDocumento = doc)
            .Returns(Task.CompletedTask);

        var attachments = new List<ProcessEmailMensajeAttachmentDto>
        {
            new("informe.pdf", "application/pdf", 102400, new byte[] { 0x25, 0x50, 0x44, 0x46 }),
            new("foto.jpg", "image/jpeg", 204800, new byte[] { 0xFF, 0xD8 })
        };

        var cmd = new ProcessEmailMensajeCommand(
            mensajeId, usuarioId,
            Adjuntos: attachments);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.Estado.Should().Be(EstadoEmailMensaje.Procesado);
        result.FormatoClasificado.Should().Be(TipoFormato.MEM);
        result.DocumentoId.Should().NotBeNull();

        savedDocumento.Should().NotBeNull();
        savedDocumento!.Formato.Should().Be(TipoFormato.MEM);
        savedDocumento.Materia.Should().Be("Solicitud de información");
        savedDocumento.Remitente.Should().Be("remitente@cl");
        savedDocumento.Estado.Should().Be(EstadoDocumento.Pendiente);
        savedDocumento.EsExterno.Should().BeTrue();
        savedDocumento.Correlativo.Should().Be(0);
        savedDocumento.Numero.Should().Be(mensaje.MessageId);

        _bandejaRepoMock.Verify(r => r.SaveAsync(
            It.IsAny<Documento>(), It.IsAny<CancellationToken>()), Times.Once);

        _emailRepoMock.Verify(r => r.UpdateMensajeAsync(
            It.Is<EmailMensaje>(m => m.Estado == EstadoEmailMensaje.Procesado),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Classify_With_First_Matching_Rule()
    {
        var cuentaId = Guid.NewGuid();
        var mensajeId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();

        var mensaje = EmailMensaje.Crear(
            mensajeId, cuentaId,
            "<msg-002@cl>", "proveedor@externo.cl",
            "Factura electrónica",
            "Cuerpo",
            DateTime.UtcNow, false);

        _emailRepoMock.Setup(r => r.GetMensajeByIdAsync(mensajeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mensaje);

        var reglas = new List<EmailClassificationRule>
        {
            EmailClassificationRule.Crear(
                Guid.NewGuid(), cuentaId, "Facturas",
                TipoReglaEmail.AsuntoContiene, "Factura",
                TipoFormato.REC, 1, departamentoId)
        };

        _emailRepoMock.Setup(r => r.GetReglasActivasAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reglas);

        _classificationMock.Setup(c => c.Classify(
                It.IsAny<EmailInboxItem>(),
                It.IsAny<IReadOnlyList<EmailClassificationRule>>()))
            .Returns(new EmailClassificationResult(TipoFormato.REC, departamentoId, reglas[0].Id));

        Documento? savedDocumento = null;
        _bandejaRepoMock.Setup(r => r.SaveAsync(
                It.IsAny<Documento>(), It.IsAny<CancellationToken>()))
            .Callback<Documento, CancellationToken>((doc, _) => savedDocumento = doc);

        var cmd = new ProcessEmailMensajeCommand(
            mensajeId, Guid.NewGuid(),
            Adjuntos: []);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.FormatoClasificado.Should().Be(TipoFormato.REC);
        result.DepartamentoDestinoId.Should().Be(departamentoId);
        savedDocumento!.Formato.Should().Be(TipoFormato.REC);
        savedDocumento.Numero.Should().Be(mensaje.MessageId);
    }

    [Fact]
    public async Task Should_Throw_When_Mensaje_Already_Processed()
    {
        var mensajeId = Guid.NewGuid();
        var mensaje = EmailMensaje.Crear(
            mensajeId, Guid.NewGuid(),
            "<id>", "from@cl", "Subject", "Body",
            DateTime.UtcNow, false);
        mensaje.MarcarProcesado(Guid.NewGuid());

        _emailRepoMock.Setup(r => r.GetMensajeByIdAsync(mensajeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mensaje);

        var cmd = new ProcessEmailMensajeCommand(mensajeId, Guid.NewGuid());
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*no está en estado Pendiente*");
    }
}
