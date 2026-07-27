using DocFlow.Application.Documentos.Online.Queries.GetCurrentDocumentoOnline;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Queries;

public class GetCurrentDocumentoOnlineHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _repoMock = new();
    private readonly GetCurrentDocumentoOnlineHandler _handler;

    public GetCurrentDocumentoOnlineHandlerTests()
    {
        _handler = new GetCurrentDocumentoOnlineHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Return_Current_State_For_Existing_DocumentoOnline()
    {
        var documentoId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var query = new GetCurrentDocumentoOnlineQuery(documentoId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Estado.Should().Be("Borrador");
        result.VersionActual.Should().Be(0);
        result.EditadoPor.Should().BeNull();
        result.FechaEdicion.Should().BeNull();
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Not_Found()
    {
        var documentoId = Guid.NewGuid();

        _repoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var query = new GetCurrentDocumentoOnlineQuery(documentoId);
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"No existe DocumentoOnline para el Documento {documentoId}.");
    }

    [Fact]
    public async Task Should_Reflect_Estado_After_Save()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/OFI.docx");

        online.RegistrarGuardado(usuarioId);

        _repoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var query = new GetCurrentDocumentoOnlineQuery(documentoId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Estado.Should().Be("Guardado");
        result.VersionActual.Should().Be(1);
    }

    [Fact]
    public async Task Should_Return_Null_EditadoPor_When_Not_Yet_Edited()
    {
        var documentoId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var query = new GetCurrentDocumentoOnlineQuery(documentoId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.EditadoPor.Should().BeNull();
        result.FechaEdicion.Should().BeNull();
    }
}
