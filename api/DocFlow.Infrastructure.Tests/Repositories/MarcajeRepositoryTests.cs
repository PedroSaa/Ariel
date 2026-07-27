using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class MarcajeRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DocFlowDbContext _db;
    private readonly MarcajeRepository _repo;

    public MarcajeRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new DocFlowDbContext(options);
        _db.Database.EnsureCreated();
        _repo = new MarcajeRepository(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetHoyPorEmpleadoAsync_Should_Filter_By_Employee_And_Local_Date()
    {
        var empleadoId = Guid.NewGuid();
        var departamentoId = await SeedEmployeeAsync(empleadoId);
        var otroEmpleadoId = Guid.NewGuid();
        var hoy = new DateOnly(2026, 5, 14);

        await SeedEmployeeAsync(otroEmpleadoId, departamentoId: departamentoId);

        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc), hoy));
        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Salida, new DateTime(2026, 5, 13, 18, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 5, 13)));
        await _repo.AddAsync(CreateMarcaje(otroEmpleadoId, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 9, 0, 0, DateTimeKind.Utc), hoy));

        var result = await _repo.GetHoyPorEmpleadoAsync(empleadoId, hoy, CancellationToken.None);

        result.Should().ContainSingle();
        result[0].FechaLocal.Should().Be(hoy);
        result[0].EmpleadoId.Should().Be(empleadoId);
    }

    [Fact]
    public async Task GetHistorialPorEmpleadoAsync_Should_Return_Newest_First_With_Paging()
    {
        var empleadoId = Guid.NewGuid();
        var departamentoId = await SeedEmployeeAsync(empleadoId);

        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 12, 8, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 5, 12)));
        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Salida, new DateTime(2026, 5, 13, 8, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 5, 13)));
        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 5, 14)));

        var result = await _repo.GetHistorialPorEmpleadoAsync(empleadoId, 1, 2, CancellationToken.None);

        result.Total.Should().Be(3);
        result.Items.Should().HaveCount(2);
        result.Items[0].FechaHora.Should().BeAfter(result.Items[1].FechaHora);
    }

    [Fact]
    public async Task GetResumenDepartamentoAsync_Should_Filter_By_Department_And_Date()
    {
        var departamentoId = await SeedEmployeeAsync(Guid.NewGuid());
        var otroDepartamentoId = await SeedEmployeeAsync(Guid.NewGuid(), "Finanzas", "FIN");
        var fecha = new DateOnly(2026, 5, 14);
        var empleadoA = Guid.NewGuid();
        var empleadoB = Guid.NewGuid();
        var otroEmpleadoId = Guid.NewGuid();

        await SeedEmployeeAsync(empleadoA, "Operaciones", "OPE", departamentoId);
        await SeedEmployeeAsync(empleadoB, "Operaciones", "OPE", departamentoId);
        await SeedEmployeeAsync(otroEmpleadoId, "Finanzas", "FIN", otroDepartamentoId);

        await _repo.AddAsync(CreateMarcaje(empleadoA, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc), fecha));
        await _repo.AddAsync(CreateMarcaje(empleadoA, departamentoId, TipoMarcaje.Salida, new DateTime(2026, 5, 14, 17, 0, 0, DateTimeKind.Utc), fecha));
        await _repo.AddAsync(CreateMarcaje(empleadoB, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 9, 0, 0, DateTimeKind.Utc), fecha));
        await _repo.AddAsync(CreateMarcaje(otroEmpleadoId, otroDepartamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc), fecha));

        var result = await _repo.GetResumenDepartamentoAsync(departamentoId, fecha, 1, 10, CancellationToken.None);

        result.Total.Should().Be(2);
        result.Items.Should().OnlyContain(x => x.DepartamentoId == departamentoId && x.FechaLocal == fecha);
        result.Items.Single(x => x.EmpleadoId == empleadoA).TotalMarcajes.Should().Be(2);
        result.Items.Single(x => x.EmpleadoId == empleadoA).UltimoTipo.Should().Be(TipoMarcaje.Salida);
    }

    [Fact]
    public async Task GetResumenDepartamentoAsync_Should_Execute_With_Relational_Sqlite_Translation()
    {
        var departamentoId = await SeedEmployeeAsync(Guid.NewGuid());
        var fecha = new DateOnly(2026, 5, 14);
        var empleadoId = Guid.NewGuid();

        await SeedEmployeeAsync(empleadoId, departamentoId: departamentoId);
        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Entrada, new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc), fecha));
        await _repo.AddAsync(CreateMarcaje(empleadoId, departamentoId, TipoMarcaje.Salida, new DateTime(2026, 5, 14, 18, 0, 0, DateTimeKind.Utc), fecha));

        var act = () => _repo.GetResumenDepartamentoAsync(departamentoId, fecha, 1, 10, CancellationToken.None);

        var result = await act.Should().NotThrowAsync();
        result.Subject.Items.Should().ContainSingle();
        result.Subject.Items[0].UltimoTipo.Should().Be(TipoMarcaje.Salida);
    }

    private async Task<Guid> SeedEmployeeAsync(Guid empleadoId, string nombreDepartamento = "Operaciones", string codigoDepartamento = "OPE", Guid? departamentoId = null)
    {
        var deptoId = departamentoId ?? Guid.NewGuid();

        if (!await _db.Departamentos.AnyAsync(x => x.Id == deptoId))
            await _db.Departamentos.AddAsync(Departamento.Crear(deptoId, nombreDepartamento, codigoDepartamento));

        if (!await _db.Set<Usuario>().AnyAsync(x => x.Id == empleadoId))
            await _db.AddAsync(Usuario.Crear(empleadoId, $"Usuario {empleadoId}", $"{empleadoId}@test.cl", deptoId));

        await _db.SaveChangesAsync();
        return deptoId;
    }

    private static Marcaje CreateMarcaje(Guid empleadoId, Guid departamentoId, TipoMarcaje tipo, DateTime fechaHoraUtc, DateOnly fechaLocal)
        => Marcaje.Registrar(Guid.NewGuid(), empleadoId, tipo, fechaHoraUtc, fechaLocal, departamentoId, empleadoId);
}
