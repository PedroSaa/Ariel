using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class EmailMensajeTests
{
    [Fact]
    public void Crear_ShouldSetPendingStatus_AndProvenanceFields()
    {
        var id = Guid.NewGuid();
        var cuentaId = Guid.NewGuid();
        var recibidoEn = DateTime.UtcNow.AddMinutes(-5);

        var mensaje = EmailMensaje.Crear(
            id,
            cuentaId,
            "<message-001@municipalidad.cl>",
            "vecino@example.com",
            "Solicitud de audiencia",
            "Estimados, solicito...",
            recibidoEn,
            tieneAdjuntos: true);

        mensaje.Id.Should().Be(id);
        mensaje.CuentaId.Should().Be(cuentaId);
        mensaje.MessageId.Should().Be("<message-001@municipalidad.cl>");
        mensaje.Remitente.Should().Be("vecino@example.com");
        mensaje.Asunto.Should().Be("Solicitud de audiencia");
        mensaje.BodyPreview.Should().Be("Estimados, solicito...");
        mensaje.RecibidoEn.Should().Be(recibidoEn);
        mensaje.TieneAdjuntos.Should().BeTrue();
        mensaje.Estado.Should().Be(EstadoEmailMensaje.Pendiente);
    }

    [Fact]
    public void TieneMismaIdentidad_ShouldMatchCuentaAndMessageId_CaseInsensitive()
    {
        var cuentaId = Guid.NewGuid();
        var mensaje = CreateMensaje(cuentaId, "<MESSAGE-001@municipalidad.cl>");

        var sameIdentity = mensaje.TieneMismaIdentidad(cuentaId, "<message-001@municipalidad.cl>");

        sameIdentity.Should().BeTrue();
    }

    [Fact]
    public void TieneMismaIdentidad_ShouldRejectDifferentCuenta()
    {
        var mensaje = CreateMensaje(Guid.NewGuid(), "<message-001@municipalidad.cl>");

        var sameIdentity = mensaje.TieneMismaIdentidad(Guid.NewGuid(), "<message-001@municipalidad.cl>");

        sameIdentity.Should().BeFalse();
    }

    [Fact]
    public void Clasificar_ShouldSetFormatoAndDepartamento()
    {
        var mensaje = CreateMensaje(Guid.NewGuid(), "<message-001@municipalidad.cl>");
        var departamentoId = Guid.NewGuid();

        mensaje.Clasificar(TipoFormato.OFI, departamentoId);

        mensaje.FormatoClasificado.Should().Be(TipoFormato.OFI);
        mensaje.DepartamentoDestinoId.Should().Be(departamentoId);
    }

    [Fact]
    public void MarcarProcesado_ShouldSetDocumentoAndStatus()
    {
        var mensaje = CreateMensaje(Guid.NewGuid(), "<message-001@municipalidad.cl>");
        var documentoId = Guid.NewGuid();

        mensaje.MarcarProcesado(documentoId);

        mensaje.Estado.Should().Be(EstadoEmailMensaje.Procesado);
        mensaje.DocumentoId.Should().Be(documentoId);
        mensaje.ErrorMensaje.Should().BeNull();
    }

    [Fact]
    public void MarcarProcesado_ShouldRejectErrorStatus()
    {
        var mensaje = CreateMensaje(Guid.NewGuid(), "<message-001@municipalidad.cl>");
        mensaje.MarcarError("Adjunto bloqueado.");

        var act = () => mensaje.MarcarProcesado(Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void MarcarError_ShouldSetStatusAndMessage()
    {
        var mensaje = CreateMensaje(Guid.NewGuid(), "<message-001@municipalidad.cl>");

        mensaje.MarcarError("Adjunto bloqueado.");

        mensaje.Estado.Should().Be(EstadoEmailMensaje.Error);
        mensaje.ErrorMensaje.Should().Be("Adjunto bloqueado.");
    }

    private static EmailMensaje CreateMensaje(Guid cuentaId, string messageId) => EmailMensaje.Crear(
        Guid.NewGuid(),
        cuentaId,
        messageId,
        "vecino@example.com",
        "Solicitud de audiencia",
        "Estimados, solicito...",
        DateTime.UtcNow,
        tieneAdjuntos: false);
}
