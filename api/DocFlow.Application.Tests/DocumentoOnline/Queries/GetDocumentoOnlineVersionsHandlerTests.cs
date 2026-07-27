using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineVersions;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Queries;

public class GetDocumentoOnlineVersionsHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _repoMock = new();
    private readonly GetDocumentoOnlineVersionsHandler _handler;

    public GetDocumentoOnlineVersionsHandlerTests()
    {
        _handler = new GetDocumentoOnlineVersionsHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Return_Versions_Ordered_By_VersionNumero_Desc()
    {
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, Guid.NewGuid(), "Plantillas/OFI.docx");
        var usuarioId = Guid.NewGuid();

        var versiones = new List<VersionDocumentoOnline>
        {
            VersionDocumentoOnline.Crear(onlineId, 3, "path/v3.docx", 3000, usuarioId),
            VersionDocumentoOnline.Crear(onlineId, 2, "path/v2.docx", 2000, usuarioId),
            VersionDocumentoOnline.Crear(onlineId, 1, "path/v1.docx", 1000, usuarioId),
        };

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        _repoMock.Setup(r => r.GetVersionesAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(versiones);

        var query = new GetDocumentoOnlineVersionsQuery(onlineId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result[0].VersionNumero.Should().Be(3);
        result[1].VersionNumero.Should().Be(2);
        result[2].VersionNumero.Should().Be(1);
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Not_Found()
    {
        var onlineId = Guid.NewGuid();

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var query = new GetDocumentoOnlineVersionsQuery(onlineId);
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"DocumentoOnline {onlineId} no encontrado.");
    }

    [Fact]
    public async Task Should_Return_Empty_List_When_No_Versions()
    {
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, Guid.NewGuid(), "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        _repoMock.Setup(r => r.GetVersionesAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<VersionDocumentoOnline>());

        var query = new GetDocumentoOnlineVersionsQuery(onlineId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Should_Map_Version_Fields_Correctly()
    {
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, Guid.NewGuid(), "Plantillas/OFI.docx");
        var usuarioId = Guid.NewGuid();
        var fecha = new DateTime(2026, 5, 13, 10, 30, 0, DateTimeKind.Utc);

        // Crear versión con reflection para setear la fecha
        var version = VersionDocumentoOnline.Crear(onlineId, 1, "path/v1.docx", 1024, usuarioId);
        version.GetType().GetProperty(nameof(VersionDocumentoOnline.FechaCreacion))
            ?.SetValue(version, fecha);

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        _repoMock.Setup(r => r.GetVersionesAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<VersionDocumentoOnline> { version });

        var query = new GetDocumentoOnlineVersionsQuery(onlineId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].VersionNumero.Should().Be(1);
        result[0].TamanoBytes.Should().Be(1024);
    }
}
