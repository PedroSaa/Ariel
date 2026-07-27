using DocFlow.Application.Firmas.Commands.ValidarFirma;
using DocFlow.Application.Integraciones;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Firmas.Commands.ValidarFirma;

public class ValidarFirmaCommandHandlerTests
{
    private readonly Mock<IFirmaTicketRepository> _ticketRepoMock = new();
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly Mock<IFirmaGobService> _firmaGobServiceMock = new();
    private readonly ValidarFirmaHandler _handler;

    public ValidarFirmaCommandHandlerTests()
    {
        _handler = new ValidarFirmaHandler(
            _ticketRepoMock.Object,
            _bandejaRepoMock.Object,
            _firmaGobServiceMock.Object);
    }

    private static FirmaTicket BuildTicket(EstadoFirma estado = EstadoFirma.Pendiente)
    {
        var ticket = FirmaTicket.Crear(Guid.NewGuid(), Guid.NewGuid(), "FGOB-test");
        if (estado == EstadoFirma.EnProceso)
            ticket.IniciarProceso();
        else if (estado == EstadoFirma.Firmado)
        {
            ticket.Firmar(DateTime.UtcNow);
        }
        else if (estado == EstadoFirma.Rechazado)
        {
            ticket.Rechazar("test");
        }
        else if (estado == EstadoFirma.Expirado)
        {
            ticket.Expirar();
        }
        return ticket;
    }

    private static Documento BuildDocumento()
    {
        var doc = Documento.Crear(
            Guid.NewGuid(), 1, "DOC-001",
            DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.ORD, "Remitente", "Materia",
            creadoPor: Guid.NewGuid());
        doc.Recibir();
        return doc;
    }

    [Fact]
    public async Task Happy_Path_Ticket_Becomes_Firmado_And_Documento_Firmar_Called()
    {
        var ticket = BuildTicket(EstadoFirma.Pendiente);
        var ticketId = ticket.Id;
        var doc = BuildDocumento();

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);
        _firmaGobServiceMock.Setup(s => s.ValidarFirma(ticket.ExternalTicketId!, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobValidacionResult(true, true, null));
        _bandejaRepoMock.Setup(r => r.GetByIdAsync(ticket.DocumentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        var cmd = new ValidarFirmaCommand(ticketId, Guid.NewGuid());
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Firmado");
        _bandejaRepoMock.Verify(r => r.SaveAsync(doc, It.IsAny<CancellationToken>()), Times.Once);
        _ticketRepoMock.Verify(r => r.UpdateAsync(ticket, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Happy_Path_Works_From_EnProceso_State()
    {
        var ticket = BuildTicket(EstadoFirma.EnProceso);
        var doc = BuildDocumento();

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);
        _firmaGobServiceMock.Setup(s => s.ValidarFirma(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobValidacionResult(true, true, null));
        _bandejaRepoMock.Setup(r => r.GetByIdAsync(ticket.DocumentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        var cmd = new ValidarFirmaCommand(ticket.Id, Guid.NewGuid());
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Firmado");
    }

    [Fact]
    public async Task Service_Returns_Rejection_Ticket_Becomes_Rechazado_And_Documento_Not_Saved()
    {
        var ticket = BuildTicket(EstadoFirma.Pendiente);

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);
        _firmaGobServiceMock.Setup(s => s.ValidarFirma(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobValidacionResult(false, true, "Firma rechazada por el servicio."));

        var cmd = new ValidarFirmaCommand(ticket.Id, Guid.NewGuid());
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Rechazado");
        _bandejaRepoMock.Verify(
            r => r.SaveAsync(It.IsAny<Documento>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _ticketRepoMock.Verify(r => r.UpdateAsync(ticket, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Throws_KeyNotFoundException_When_Ticket_Not_Found()
    {
        var ticketId = Guid.NewGuid();

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FirmaTicket?)null);

        var cmd = new ValidarFirmaCommand(ticketId, Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{ticketId}*");
    }

    [Fact]
    public async Task Throws_InvalidOperationException_When_Ticket_Is_In_Terminal_State_Firmado()
    {
        var ticket = BuildTicket(EstadoFirma.Firmado);

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        var cmd = new ValidarFirmaCommand(ticket.Id, Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*no puede ser validado*");
    }

    [Fact]
    public async Task Throws_InvalidOperationException_When_Ticket_Is_Rechazado()
    {
        var ticket = BuildTicket(EstadoFirma.Rechazado);

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        var cmd = new ValidarFirmaCommand(ticket.Id, Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Does_Not_Call_ExternalService_When_Ticket_Not_Found()
    {
        _ticketRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((FirmaTicket?)null);

        var cmd = new ValidarFirmaCommand(Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(cmd, CancellationToken.None));

        _firmaGobServiceMock.Verify(
            s => s.ValidarFirma(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Rejection_Result_Includes_Observacion_From_Service()
    {
        var ticket = BuildTicket(EstadoFirma.Pendiente);
        var errorMessage = "Firma inválida por certificado expirado.";

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);
        _firmaGobServiceMock.Setup(s => s.ValidarFirma(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobValidacionResult(false, true, errorMessage));

        var cmd = new ValidarFirmaCommand(ticket.Id, Guid.NewGuid());
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Rechazado");
        result.Observacion.Should().Be(errorMessage);
    }

    [Fact]
    public async Task FechaValidacion_Is_Set_On_Success()
    {
        var ticket = BuildTicket(EstadoFirma.Pendiente);
        var doc = BuildDocumento();
        var beforeCall = DateTime.UtcNow.AddSeconds(-1);

        _ticketRepoMock.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);
        _firmaGobServiceMock.Setup(s => s.ValidarFirma(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobValidacionResult(true, true, null));
        _bandejaRepoMock.Setup(r => r.GetByIdAsync(ticket.DocumentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        var cmd = new ValidarFirmaCommand(ticket.Id, Guid.NewGuid());
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.FechaValidacion.Should().NotBeNull();
        result.FechaValidacion!.Value.Should().BeAfter(beforeCall);
    }
}
