using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories.RRHH;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class JornadaRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DocFlowDbContext _db;
    private readonly JornadaRepository _repo;

    public JornadaRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new DocFlowDbContext(options);
        _db.Database.EnsureCreated();
        _repo = new JornadaRepository(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_Should_Persist_Jornada()
    {
        var jornada = Jornada.Crear(Guid.NewGuid(), "Jornada Test", Guid.NewGuid());
        await _repo.AddAsync(jornada);

        var found = await _repo.GetByIdAsync(jornada.Id);
        found.Should().NotBeNull();
        found!.Nombre.Should().Be("Jornada Test");
    }

    [Fact]
    public async Task AddAsync_Should_Persist_With_Bloques()
    {
        var jornada = Jornada.Crear(Guid.NewGuid(), "Con Bloques", Guid.NewGuid());
        jornada.AgregarBloque(new JornadaBloque(DiaSemana.Lunes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));
        jornada.AgregarBloque(new JornadaBloque(DiaSemana.Martes, new TimeOnly(8, 0), new TimeOnly(17, 0), 60));

        await _repo.AddAsync(jornada);

        var found = await _repo.GetByIdAsync(jornada.Id);
        found.Should().NotBeNull();
        found!.Bloques.Should().HaveCount(2);
        found.Bloques.Should().Contain(b => b.DiaSemana == DiaSemana.Lunes);
        found.Bloques.Should().Contain(b => b.DiaSemana == DiaSemana.Martes);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Not_Found()
    {
        var result = await _repo.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task SaveAsync_Should_Update_Jornada()
    {
        var jornada = Jornada.Crear(Guid.NewGuid(), "Original", Guid.NewGuid());
        await _repo.AddAsync(jornada);

        jornada.Actualizar("Actualizada", "Nueva desc", 10);
        await _repo.SaveAsync(jornada);

        var found = await _repo.GetByIdAsync(jornada.Id);
        found!.Nombre.Should().Be("Actualizada");
        found.ToleranciaAtrasoMinutos.Should().Be(10);
    }

    [Fact]
    public async Task GetListAsync_Should_Return_All_Jornadas_With_Paging()
    {
        for (var i = 1; i <= 5; i++)
            await _repo.AddAsync(Jornada.Crear(Guid.NewGuid(), $"Jornada {i}", Guid.NewGuid()));

        var (items, total) = await _repo.GetListAsync(new JornadaFilters(Page: 1, PageSize: 3));

        total.Should().Be(5);
        items.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetListAsync_Should_Filter_By_Nombre()
    {
        await _repo.AddAsync(Jornada.Crear(Guid.NewGuid(), "Jornada Diurna", Guid.NewGuid()));
        await _repo.AddAsync(Jornada.Crear(Guid.NewGuid(), "Jornada Nocturna", Guid.NewGuid()));
        await _repo.AddAsync(Jornada.Crear(Guid.NewGuid(), "Turno Especial", Guid.NewGuid()));

        var (items, total) = await _repo.GetListAsync(new JornadaFilters(Nombre: "Jornada"));

        total.Should().Be(2);
        items.Should().OnlyContain(j => j.Nombre.Contains("Jornada"));
    }

    [Fact]
    public async Task GetListAsync_Should_Filter_SoloActivas()
    {
        var activa = Jornada.Crear(Guid.NewGuid(), "Activa", Guid.NewGuid());
        var inactiva = Jornada.Crear(Guid.NewGuid(), "Inactiva", Guid.NewGuid());
        inactiva.Desactivar();
        await _repo.AddAsync(activa);
        await _repo.AddAsync(inactiva);

        var (items, total) = await _repo.GetListAsync(new JornadaFilters(SoloActivas: true));

        total.Should().Be(1);
        items.Should().OnlyContain(j => j.Activa);
    }

    [Fact]
    public async Task GetListAsync_Page2_Should_Return_Correct_Items()
    {
        for (var i = 1; i <= 5; i++)
            await _repo.AddAsync(Jornada.Crear(Guid.NewGuid(), $"Jornada {i:D2}", Guid.NewGuid()));

        var (items, total) = await _repo.GetListAsync(new JornadaFilters(Page: 2, PageSize: 2));

        total.Should().Be(5);
        items.Should().HaveCount(2);
    }
}
