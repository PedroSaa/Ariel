using DocFlow.Application.Firmas.Commands.SolicitarFirma;
using DocFlow.Application.Integraciones;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Firmas.Commands.SolicitarFirma;

public class SolicitarFirmaCommandHandlerTests
{
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly Mock<IFirmaTicketRepository> _ticketRepoMock = new();
    private readonly Mock<IFirmaGobService> _firmaGobServiceMock = new();
    private readonly SolicitarFirmaHandler _handler;

    public SolicitarFirmaCommandHandlerTests()
    {
        _handler = new SolicitarFirmaHandler(
            _bandejaRepoMock.Object,
            _ticketRepoMock.Object,
            _firmaGobServiceMock.Object);
    }

    private static Documento BuildDocumento(EstadoDocumento estado)
    {
        var doc = Documento.Crear(
            Guid.NewGuid(), 1, "NUM-001",
            DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.ORD, "Remitente Test", "Materia Test",
            creadoPor: Guid.NewGuid());

        // Transition to desired state
        if (estado == EstadoDocumento.Recibido)
            doc.Recibir();
        else if (estado == EstadoDocumento.EnProceso)
        {
            doc.Recibir();
            doc.IniciarProceso();
        }

        return doc;
    }

    [Fact]
    public async Task Happy_Path_Creates_Ticket_With_ExternalId()
    {
        var documentoId = Guid.NewGuid();
        var solicitadoPor = Guid.NewGuid();
        var externalId = "FGOB-abc123";

        var doc = BuildDocumento(EstadoDocumento.Recibido);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);
        _ticketRepoMock.Setup(r => r.ExistePendienteAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _firmaGobServiceMock.Setup(s => s.SolicitarTicket(documentoId, solicitadoPor, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobTicketResult(externalId, true, null));

        var cmd = new SolicitarFirmaCommand(documentoId, solicitadoPor);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocumentoId.Should().Be(documentoId);
        result.ExternalTicketId.Should().Be(externalId);
        result.Estado.Should().Be("Pendiente");
        result.TicketId.Should().NotBeEmpty();

        _ticketRepoMock.Verify(r => r.AddAsync(It.IsAny<FirmaTicket>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Happy_Path_Works_With_EnProceso_Document()
    {
        var documentoId = Guid.NewGuid();
        var solicitadoPor = Guid.NewGuid();

        var doc = BuildDocumento(EstadoDocumento.EnProceso);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);
        _ticketRepoMock.Setup(r => r.ExistePendienteAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _firmaGobServiceMock.Setup(s => s.SolicitarTicket(documentoId, solicitadoPor, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobTicketResult("FGOB-xyz", true, null));

        var cmd = new SolicitarFirmaCommand(documentoId, solicitadoPor);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Pendiente");
    }

    [Fact]
    public async Task Throws_KeyNotFoundException_When_Documento_Not_Found()
    {
        var documentoId = Guid.NewGuid();

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Documento?)null);

        var cmd = new SolicitarFirmaCommand(documentoId, Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{documentoId}*");
    }

    [Fact]
    public async Task Throws_InvalidOperationException_When_Documento_In_Invalid_State()
    {
        var documentoId = Guid.NewGuid();

        var doc = Documento.Crear(
            Guid.NewGuid(), 1, "NUM-002",
            DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.ORD, "Remitente", "Materia",
            creadoPor: Guid.NewGuid());
        // doc is Pendiente — not eligible

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        var cmd = new SolicitarFirmaCommand(documentoId, Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*elegible*");
    }

    [Fact]
    public async Task Throws_InvalidOperationException_When_Active_Ticket_Exists()
    {
        var documentoId = Guid.NewGuid();
        var doc = BuildDocumento(EstadoDocumento.Recibido);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);
        _ticketRepoMock.Setup(r => r.ExistePendienteAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var cmd = new SolicitarFirmaCommand(documentoId, Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*activo*");
    }

    [Fact]
    public async Task Does_Not_Call_ExternalService_When_Preconditions_Fail()
    {
        var documentoId = Guid.NewGuid();

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Documento?)null);

        var cmd = new SolicitarFirmaCommand(documentoId, Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(cmd, CancellationToken.None));

        _firmaGobServiceMock.Verify(
            s => s.SolicitarTicket(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Does_Not_Add_Ticket_When_ExistePendiente_Is_True()
    {
        var documentoId = Guid.NewGuid();
        var doc = BuildDocumento(EstadoDocumento.Recibido);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);
        _ticketRepoMock.Setup(r => r.ExistePendienteAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var cmd = new SolicitarFirmaCommand(documentoId, Guid.NewGuid());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(cmd, CancellationToken.None));

        _ticketRepoMock.Verify(
            r => r.AddAsync(It.IsAny<FirmaTicket>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Ticket_Saved_With_Correct_DocumentoId_And_SolicitadoPor()
    {
        var documentoId = Guid.NewGuid();
        var solicitadoPor = Guid.NewGuid();
        var doc = BuildDocumento(EstadoDocumento.Recibido);

        FirmaTicket? savedTicket = null;

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);
        _ticketRepoMock.Setup(r => r.ExistePendienteAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _firmaGobServiceMock.Setup(s => s.SolicitarTicket(documentoId, solicitadoPor, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobTicketResult("FGOB-saved", true, null));
        _ticketRepoMock.Setup(r => r.AddAsync(It.IsAny<FirmaTicket>(), It.IsAny<CancellationToken>()))
            .Callback<FirmaTicket, CancellationToken>((t, _) => savedTicket = t);

        var cmd = new SolicitarFirmaCommand(documentoId, solicitadoPor);
        await _handler.Handle(cmd, CancellationToken.None);

        savedTicket.Should().NotBeNull();
        savedTicket!.DocumentoId.Should().Be(documentoId);
        savedTicket.SolicitadoPor.Should().Be(solicitadoPor);
        savedTicket.Estado.Should().Be(EstadoFirma.Pendiente);
        savedTicket.ExternalTicketId.Should().Be("FGOB-saved");
    }

    [Fact]
    public async Task ExternalService_Receives_Correct_Parameters()
    {
        var documentoId = Guid.NewGuid();
        var solicitadoPor = Guid.NewGuid();
        var doc = BuildDocumento(EstadoDocumento.Recibido);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);
        _ticketRepoMock.Setup(r => r.ExistePendienteAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _firmaGobServiceMock.Setup(s => s.SolicitarTicket(documentoId, solicitadoPor, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FirmaGobTicketResult("FGOB-verify", true, null));

        var cmd = new SolicitarFirmaCommand(documentoId, solicitadoPor);
        await _handler.Handle(cmd, CancellationToken.None);

        _firmaGobServiceMock.Verify(
            s => s.SolicitarTicket(documentoId, solicitadoPor, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
