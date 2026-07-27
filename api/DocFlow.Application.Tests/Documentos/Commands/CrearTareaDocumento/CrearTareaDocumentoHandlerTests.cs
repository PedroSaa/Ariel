using DocFlow.Application.Documentos.Commands.CrearTareaDocumento;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Documentos.Commands.CrearTareaDocumento;

public class CrearTareaDocumentoHandlerTests
{
    private readonly Mock<IDocumentoRepository> _repoMock = new();
    private readonly CrearTareaDocumentoHandler _handler;

    public CrearTareaDocumentoHandlerTests()
    {
        _handler = new CrearTareaDocumentoHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Persist_New_Task_Using_Repository()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var asignadoAId = Guid.NewGuid();
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0001", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        var mandante = Usuario.Crear(usuarioId, "Usuario Mandante", "mandante@docflow.cl", Domain.Enums.RolUsuario.Usuario);
        var asignadoA = Usuario.Crear(asignadoAId, "Usuario Asignado", "asignado@docflow.cl", Domain.Enums.RolUsuario.Usuario);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);
        _repoMock.Setup(r => r.GetUsuarioByIdAsync(usuarioId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandante);
        _repoMock.Setup(r => r.GetUsuarioByIdAsync(asignadoAId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(asignadoA);

        var cmd = new CrearTareaDocumentoCommand(
            documentoId,
            usuarioId,
            "Revisar oficio",
            asignadoAId,
            "Observación",
            null,
            null);

        var tareaId = await _handler.Handle(cmd, CancellationToken.None);

        tareaId.Should().NotBe(Guid.Empty);
        _repoMock.Verify(r => r.AddTareaAsync(
            It.Is<Tarea>(t =>
                t.Id == tareaId &&
                t.DocumentoId == documentoId &&
                t.Descripcion == "Revisar oficio" &&
                t.AsignadoAId == asignadoAId &&
                t.MandanteId == usuarioId &&
                t.Respuestas.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Normalize_Unspecified_Dates_To_Utc()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0002", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        var mandante = Usuario.Crear(usuarioId, "Usuario Mandante", "mandante@docflow.cl", Domain.Enums.RolUsuario.Usuario);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);
        _repoMock.Setup(r => r.GetUsuarioByIdAsync(usuarioId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandante);

        var baseDate = DateTime.UtcNow.Date.AddDays(1);
        var fechaRespuesta = DateTime.SpecifyKind(baseDate.AddHours(10).AddMinutes(30), DateTimeKind.Unspecified);
        var fechaCumplimiento = DateTime.SpecifyKind(baseDate.AddHours(15), DateTimeKind.Unspecified);

        var cmd = new CrearTareaDocumentoCommand(
            documentoId,
            usuarioId,
            "Revisar oficio",
            null,
            null,
            fechaRespuesta,
            fechaCumplimiento);

        await _handler.Handle(cmd, CancellationToken.None);

        _repoMock.Verify(r => r.AddTareaAsync(
            It.Is<Tarea>(t =>
                t.FechaRespuesta.HasValue &&
                t.FechaRespuesta.Value.Kind == DateTimeKind.Utc &&
                t.FechaCumplimiento.HasValue &&
                t.FechaCumplimiento.Value.Kind == DateTimeKind.Utc),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Allow_Today_As_Valid_Date()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0003", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        var mandante = Usuario.Crear(usuarioId, "Usuario Mandante", "mandante@docflow.cl", Domain.Enums.RolUsuario.Usuario);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);
        _repoMock.Setup(r => r.GetUsuarioByIdAsync(usuarioId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandante);

        var today = DateTime.UtcNow.Date;

        var cmd = new CrearTareaDocumentoCommand(
            documentoId,
            usuarioId,
            "Revisar oficio",
            null,
            null,
            today,
            today);

        var act = await _handler.Handle(cmd, CancellationToken.None);

        act.Should().NotBe(Guid.Empty);
    }
}
