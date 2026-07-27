using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class ExpedienteRepositoryTests : IDisposable
{
    private readonly DocFlowDbContext _db;
    private readonly ExpedienteRepository _repo;
    private readonly Guid _seedUserId;

    public ExpedienteRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _db = new DocFlowDbContext(options);
        _repo = new ExpedienteRepository(_db);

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
    public async Task SaveAndGetById_ShouldPersistAndRetrieve()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", Guid.NewGuid());
        await _repo.SaveAsync(expediente);

        var result = await _repo.GetByIdAsync(expediente.Id);
        result.Should().NotBeNull();
        result!.NumeroExpediente.Should().Be("EXP-001");
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByEstado()
    {
        var e1 = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test1", Guid.NewGuid());
        var e2 = Expediente.Crear(Guid.NewGuid(), "EXP-002", "Test2", Guid.NewGuid());
        // Set e2 to Cerrado
        e2.Cerrar();

        await _repo.SaveAsync(e1);
        await _repo.SaveAsync(e2);

        var (items, total) = await _repo.SearchAsync(
            null, "Cerrado", null, null, null, null, null, null, null, 1, 10);

        total.Should().Be(1);
        items[0].Id.Should().Be(e2.Id);
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByBusqueda()
    {
        var e1 = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Alfa", Guid.NewGuid());
        var e2 = Expediente.Crear(Guid.NewGuid(), "EXP-002", "Beta", Guid.NewGuid(),
            descripcion: "Contiene keyword");

        await _repo.SaveAsync(e1);
        await _repo.SaveAsync(e2);

        var (items, total) = await _repo.SearchAsync(
            "keyword", null, null, null, null, null, null, null, null, 1, 10);

        total.Should().Be(1);
        items[0].Id.Should().Be(e2.Id);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnPaginated()
    {
        for (int i = 0; i < 15; i++)
        {
            var e = Expediente.Crear(Guid.NewGuid(), $"EXP-{i:D3}", $"Test {i}", Guid.NewGuid());
            await _repo.SaveAsync(e);
        }

        var (items, total) = await _repo.SearchAsync(
            null, null, null, null, null, null, null, null, null, 1, 5);

        total.Should().Be(15);
        items.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetWithDocumentsAsync_ShouldIncludeDocuments()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", Guid.NewGuid());
        await _repo.SaveAsync(exp);

        var doc = Documento.Crear(Guid.NewGuid(), 1, "DOC-001",
            DateOnly.FromDateTime(DateTime.Today), TipoFormato.OFI,
            "Remitente", "Materia", Guid.NewGuid());
        _db.Documentos.Add(doc);
        await _db.SaveChangesAsync();
        var link = ExpedienteDocumento.Crear(exp.Id, doc.Id, Guid.NewGuid());
        await _repo.AddDocumentoAsync(link);

        var result = await _repo.GetWithDocumentsAsync(exp.Id);
        result.Should().NotBeNull();
        result!.Documentos.Should().HaveCount(1);
    }

    [Fact]
    public async Task AddAndRemoveDocumento_ShouldWork()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", Guid.NewGuid());
        await _repo.SaveAsync(exp);
        var doc = Documento.Crear(Guid.NewGuid(), 1, "DOC-001",
            DateOnly.FromDateTime(DateTime.Today), TipoFormato.OFI,
            "Remitente", "Materia", Guid.NewGuid());
        _db.Documentos.Add(doc);
        await _db.SaveChangesAsync();
        var link = ExpedienteDocumento.Crear(exp.Id, doc.Id, Guid.NewGuid());
        await _repo.AddDocumentoAsync(link);

        var found = await _repo.GetDocumentoLinkAsync(exp.Id, doc.Id);
        found.Should().NotBeNull();

        await _repo.RemoveDocumentoAsync(found!);
        var afterRemove = await _repo.GetDocumentoLinkAsync(exp.Id, doc.Id);
        afterRemove.Should().BeNull();
    }

    [Fact]
    public async Task GetDocumentosAsync_ShouldReturnAllDocsForExpediente()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", Guid.NewGuid());
        await _repo.SaveAsync(exp);
        var doc1 = Documento.Crear(Guid.NewGuid(), 1, "DOC-001",
            DateOnly.FromDateTime(DateTime.Today), TipoFormato.OFI,
            "Remitente", "Materia", Guid.NewGuid());
        var doc2 = Documento.Crear(Guid.NewGuid(), 2, "DOC-002",
            DateOnly.FromDateTime(DateTime.Today), TipoFormato.OFI,
            "Remitente", "Materia", Guid.NewGuid());
        _db.Documentos.AddRange(doc1, doc2);
        await _db.SaveChangesAsync();

        await _repo.AddDocumentoAsync(ExpedienteDocumento.Crear(exp.Id, doc1.Id, Guid.NewGuid()));
        await _repo.AddDocumentoAsync(ExpedienteDocumento.Crear(exp.Id, doc2.Id, Guid.NewGuid()));

        var docs = await _repo.GetDocumentosAsync(exp.Id);
        docs.Should().HaveCount(2);
    }

    [Fact]
    public async Task AddHitoAndGetHitos_ShouldWork()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", Guid.NewGuid());
        await _repo.SaveAsync(exp);
        var hito = Hito.Crear(exp.Id, "Hito 1", TipoHito.Inicio, 1);
        await _repo.AddHitoAsync(hito);

        var hitos = await _repo.GetHitosAsync(exp.Id);
        hitos.Should().HaveCount(1);
        hitos[0].Titulo.Should().Be("Hito 1");
    }

    [Fact]
    public async Task GetTreeAsync_ShouldReturnHitosOrdered()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", Guid.NewGuid());
        await _repo.SaveAsync(exp);
        var h1 = Hito.Crear(exp.Id, "Hito 2", TipoHito.Intermedio, 2);
        var h2 = Hito.Crear(exp.Id, "Hito 1", TipoHito.Inicio, 1);
        await _repo.AddHitoAsync(h1);
        await _repo.AddHitoAsync(h2);

        var tree = await _repo.GetTreeAsync(exp.Id);
        tree.Should().HaveCount(2);
        tree[0].Orden.Should().Be(1);
        tree[1].Orden.Should().Be(2);
    }

    [Fact]
    public async Task AddBitacoraAndGetBitacora_ShouldWork()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", _seedUserId);
        await _repo.SaveAsync(exp);
        var entrada = BitacoraExpediente.Crear(exp.Id, _seedUserId, "Creacion", "Creado");
        await _repo.AddBitacoraAsync(entrada);

        var bitacora = await _repo.GetBitacoraAsync(exp.Id);
        bitacora.Should().HaveCount(1);
        bitacora[0].Accion.Should().Be("Creacion");
    }

    [Fact]
    public async Task GetBitacora_ShouldFilterByDateRange()
    {
        var exp = Expediente.Crear(Guid.NewGuid(), "EXP-001", "Test", _seedUserId);
        await _repo.SaveAsync(exp);
        var entrada = BitacoraExpediente.Crear(exp.Id, _seedUserId, "Accion", "Detalle");
        await _repo.AddBitacoraAsync(entrada);

        // Filter far in the future — should return 0
        var result = await _repo.GetBitacoraAsync(exp.Id,
            desde: DateTime.UtcNow.AddDays(100),
            hasta: DateTime.UtcNow.AddDays(200));
        result.Should().BeEmpty();

        // Filter far in the past — should include everything
        result = await _repo.GetBitacoraAsync(exp.Id,
            desde: DateTime.UtcNow.AddDays(-1));
        result.Should().HaveCount(1);
    }
}
