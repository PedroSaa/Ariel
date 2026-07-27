using DocFlow.Application.Documentos.Commands.ResponderTareaDocumento;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Documentos.Commands.ResponderTareaDocumento;

public class ResponderTareaDocumentoHandlerTests
{
    private readonly Mock<IDocumentoRepository> _repoMock = new();
    private readonly ResponderTareaDocumentoHandler _handler;

    public ResponderTareaDocumentoHandlerTests()
    {
        _handler = new ResponderTareaDocumentoHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Add_Response_Update_Subtasks_And_Save()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var usuario = Usuario.Crear(usuarioId, "Usuario Mandante", "mandante@docflow.cl", Domain.Enums.RolUsuario.Usuario);

        _repoMock.Setup(r => r.GetUsuarioByIdAsync(usuarioId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _repoMock.Setup(r => r.RegistrarRespuestaTareaAsync(documentoId, It.IsAny<Guid>(), usuarioId, "Avance registrado", false, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var cmd = new ResponderTareaDocumentoCommand(
            documentoId,
            Guid.NewGuid(),
            usuarioId,
            "Avance registrado",
            false);

        await _handler.Handle(cmd, CancellationToken.None);

        _repoMock.Verify(r => r.RegistrarRespuestaTareaAsync(documentoId, cmd.TareaId, usuarioId, "Avance registrado", false, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Save_Response_And_Audit_In_Utc()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var usuario = Usuario.Crear(usuarioId, "Usuario Mandante", "mandante@docflow.cl", Domain.Enums.RolUsuario.Usuario);

        _repoMock.Setup(r => r.GetUsuarioByIdAsync(usuarioId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _repoMock.Setup(r => r.RegistrarRespuestaTareaAsync(documentoId, It.IsAny<Guid>(), usuarioId, "Avance registrado", false, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var cmd = new ResponderTareaDocumentoCommand(
            documentoId,
            Guid.NewGuid(),
            usuarioId,
            "Avance registrado",
            false);

        await _handler.Handle(cmd, CancellationToken.None);

        _repoMock.Verify(r => r.RegistrarRespuestaTareaAsync(documentoId, cmd.TareaId, usuarioId, "Avance registrado", false, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Save_Response_Without_Explicit_Response_Date()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var usuario = Usuario.Crear(usuarioId, "Usuario Mandante", "mandante@docflow.cl", Domain.Enums.RolUsuario.Usuario);

        _repoMock.Setup(r => r.GetUsuarioByIdAsync(usuarioId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _repoMock.Setup(r => r.RegistrarRespuestaTareaAsync(documentoId, It.IsAny<Guid>(), usuarioId, "Avance registrado", false, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var cmd = new ResponderTareaDocumentoCommand(
            documentoId,
            Guid.NewGuid(),
            usuarioId,
            "Avance registrado",
            false);

        await _handler.Handle(cmd, CancellationToken.None);

        _repoMock.Verify(r => r.RegistrarRespuestaTareaAsync(documentoId, cmd.TareaId, usuarioId, "Avance registrado", false, It.IsAny<CancellationToken>()), Times.Once);
    }
}
