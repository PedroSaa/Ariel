using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class ArchivadorRepositoryTests : IDisposable
{
    private readonly DocFlowDbContext _db;
    private readonly ArchivadorRepository _repo;
    private readonly Guid _seedUserId;

    public ArchivadorRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _db = new DocFlowDbContext(options);
        _repo = new ArchivadorRepository(_db);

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
        var arch = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        await _repo.SaveAsync(arch);

        var result = await _repo.GetByIdAsync(arch.Id);
        result.Should().NotBeNull();
        result!.Caja.Should().Be("Caja-01");
        result.Estado.Should().Be(EstadoArchivador.Activo);
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByAnio()
    {
        var a1 = Archivador.Crear(Guid.NewGuid(), 2025, 1, "Caja-01");
        var a2 = Archivador.Crear(Guid.NewGuid(), 2026, 1, "Caja-02");

        await _repo.SaveAsync(a1);
        await _repo.SaveAsync(a2);

        var (items, total) = await _repo.SearchAsync(anio: 2026, null, null, null, 1, 10);
        total.Should().Be(1);
        items[0].Caja.Should().Be("Caja-02");
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByMes()
    {
        var a1 = Archivador.Crear(Guid.NewGuid(), 2026, 3, "Caja-01");
        var a2 = Archivador.Crear(Guid.NewGuid(), 2026, 6, "Caja-02");

        await _repo.SaveAsync(a1);
        await _repo.SaveAsync(a2);

        var (items, total) = await _repo.SearchAsync(anio: 2026, mes: 6, null, null, 1, 10);
        total.Should().Be(1);
        items[0].Caja.Should().Be("Caja-02");
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByEstado()
    {
        var a1 = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        a1.Prestar();
        var a2 = Archivador.Crear(Guid.NewGuid(), 2026, 6, "Caja-02");

        await _repo.SaveAsync(a1);
        await _repo.SaveAsync(a2);

        var (items, total) = await _repo.SearchAsync(null, null, "EnPrestamo", null, 1, 10);
        total.Should().Be(1);
        items[0].Estado.Should().Be(EstadoArchivador.EnPrestamo);
    }

    [Fact]
    public async Task SearchAsync_ShouldFilterByBusqueda()
    {
        var a1 = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-XYZ");
        var a2 = Archivador.Crear(Guid.NewGuid(), 2026, 6, "Caja-ABC",
            descripcion: "Archivador de XYZ");

        await _repo.SaveAsync(a1);
        await _repo.SaveAsync(a2);

        var (items, total) = await _repo.SearchAsync(null, null, null, "XYZ", 1, 10);
        total.Should().Be(2); // matches both: Caja-XYZ and description
    }

    [Fact]
    public async Task AddPrestamoAndGetPrestamos_ShouldWork()
    {
        var arch = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        await _repo.SaveAsync(arch);
        var prestamo = Prestamo.Crear(arch.Id, _seedUserId, "Préstamo de prueba");
        await _repo.AddPrestamoAsync(prestamo);

        var prestamos = await _repo.GetPrestamosAsync(arch.Id);
        prestamos.Should().HaveCount(1);
        prestamos[0].Observacion.Should().Be("Préstamo de prueba");
    }

    [Fact]
    public async Task GetPrestamoActivo_ShouldReturnActiveLoan()
    {
        var arch = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        await _repo.SaveAsync(arch);
        var prestamo = Prestamo.Crear(arch.Id, _seedUserId);
        await _repo.AddPrestamoAsync(prestamo);

        var activo = await _repo.GetPrestamoActivoAsync(arch.Id);
        activo.Should().NotBeNull();
        activo!.Estado.Should().Be(EstadoPrestamo.Activo);
    }

    [Fact]
    public async Task GetPrestamoActivo_ShouldReturnNull_WhenLoanReturned()
    {
        var arch = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        await _repo.SaveAsync(arch);
        var prestamo = Prestamo.Crear(arch.Id, _seedUserId);
        prestamo.Devolver();
        await _repo.AddPrestamoAsync(prestamo);

        var activo = await _repo.GetPrestamoActivoAsync(arch.Id);
        activo.Should().BeNull();
    }

    [Fact]
    public async Task UpdatePrestamo_ShouldPersistChanges()
    {
        var arch = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        await _repo.SaveAsync(arch);
        var prestamo = Prestamo.Crear(arch.Id, _seedUserId);
        await _repo.AddPrestamoAsync(prestamo);

        prestamo.Devolver();
        await _repo.UpdatePrestamoAsync(prestamo);

        var updated = await _repo.GetPrestamosAsync(arch.Id);
        updated[0].Estado.Should().Be(EstadoPrestamo.Devuelto);
        updated[0].FechaDevolucion.Should().NotBeNull();
    }

    [Fact]
    public async Task GetWithPrestamos_ShouldIncludeLoans()
    {
        var arch = Archivador.Crear(Guid.NewGuid(), 2026, 5, "Caja-01");
        await _repo.SaveAsync(arch);
        await _repo.AddPrestamoAsync(Prestamo.Crear(arch.Id, _seedUserId));
        await _repo.AddPrestamoAsync(Prestamo.Crear(arch.Id, _seedUserId));

        var result = await _repo.GetWithPrestamosAsync(arch.Id);
        result.Should().NotBeNull();
        result!.Prestamos.Should().HaveCount(2);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnPaginated()
    {
        for (int i = 0; i < 12; i++)
        {
            var arch = Archivador.Crear(Guid.NewGuid(), 2026, i + 1, $"Caja-{i:D2}");
            await _repo.SaveAsync(arch);
        }

        var (items, total) = await _repo.SearchAsync(null, null, null, null, 1, 5);
        total.Should().Be(12);
        items.Should().HaveCount(5);
    }
}
