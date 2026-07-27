using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class DocumentoOnlineRepositoryTests : IDisposable
{
    private readonly DocFlowDbContext _db;
    private readonly DocumentoOnlineRepository _repo;
    private readonly Guid _seedUserId;

    public DocumentoOnlineRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _db = new DocFlowDbContext(options);
        _repo = new DocumentoOnlineRepository(_db);

        _seedUserId = Guid.NewGuid();
        _db.Add(Usuario.Crear(_seedUserId, "Test User", "test@docflow.cl", RolUsuario.Usuario));
        _db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        var result = await _repo.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByDocumentoIdAsync_ShouldReturnNull_WhenNotFound()
    {
        var result = await _repo.GetByDocumentoIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task SaveAndGetById_ShouldPersistAndRetrieve()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/OFI.docx");
        await _repo.SaveAsync(online);

        var result = await _repo.GetByIdAsync(online.Id);
        result.Should().NotBeNull();
        result!.PlantillaRuta.Should().Be("Plantillas/OFI.docx");
    }

    [Fact]
    public async Task SaveAndGetByDocumentoId_ShouldPersistAndRetrieve()
    {
        var docId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(Guid.NewGuid(), docId, "Plantillas/MEM.docx");
        await _repo.SaveAsync(online);

        var result = await _repo.GetByDocumentoIdAsync(docId);
        result.Should().NotBeNull();
        result!.DocumentoId.Should().Be(docId);
    }

    [Fact]
    public async Task SaveAsync_ShouldUpdate_WhenEntityAlreadyExists()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/OFI.docx");
        await _repo.SaveAsync(online);

        online.RegistrarGuardado(_seedUserId);
        await _repo.SaveAsync(online);

        var result = await _repo.GetByIdAsync(online.Id);
        result.Should().NotBeNull();
        result!.ContenidoEstado.Should().Be(EstadoDocumentoOnline.Guardado);
        result.VersionActual.Should().Be(1);
    }

    [Fact]
    public async Task AddVersionAndGetVersiones_ShouldWork()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/OFI.docx");
        await _repo.SaveAsync(online);

        var version = VersionDocumentoOnline.Crear(
            online.Id, 1, "/versiones/1/v1.docx", 1024, _seedUserId);
        await _repo.AddVersionAsync(version);

        var versiones = await _repo.GetVersionesAsync(online.Id);
        versiones.Should().HaveCount(1);
        versiones[0].VersionNumero.Should().Be(1);
    }

    [Fact]
    public async Task GetVersiones_ShouldReturnOrderedDescByVersionNumero()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/OFI.docx");
        await _repo.SaveAsync(online);

        await _repo.AddVersionAsync(
            VersionDocumentoOnline.Crear(online.Id, 1, "/v/v1.docx", 100, _seedUserId));
        await _repo.AddVersionAsync(
            VersionDocumentoOnline.Crear(online.Id, 3, "/v/v3.docx", 300, _seedUserId));
        await _repo.AddVersionAsync(
            VersionDocumentoOnline.Crear(online.Id, 2, "/v/v2.docx", 200, _seedUserId));

        var versiones = await _repo.GetVersionesAsync(online.Id);
        versiones.Should().HaveCount(3);
        versiones[0].VersionNumero.Should().Be(3);
        versiones[1].VersionNumero.Should().Be(2);
        versiones[2].VersionNumero.Should().Be(1);
    }

    [Fact]
    public async Task GetVersiones_ShouldReturnEmpty_WhenNoVersions()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/OFI.docx");
        await _repo.SaveAsync(online);

        var versiones = await _repo.GetVersionesAsync(online.Id);
        versiones.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldIncludeVersions()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/OFI.docx");
        await _repo.SaveAsync(online);

        await _repo.AddVersionAsync(
            VersionDocumentoOnline.Crear(online.Id, 1, "/v/v1.docx", 100, _seedUserId));
        await _repo.AddVersionAsync(
            VersionDocumentoOnline.Crear(online.Id, 2, "/v/v2.docx", 200, _seedUserId));

        var result = await _repo.GetByIdAsync(online.Id);
        result.Should().NotBeNull();
        result!.Versiones.Should().HaveCount(2);
    }
}
