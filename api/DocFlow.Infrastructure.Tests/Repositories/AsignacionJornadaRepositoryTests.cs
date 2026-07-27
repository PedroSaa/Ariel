using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories.RRHH;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class AsignacionJornadaRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DocFlowDbContext _db;
    private readonly AsignacionJornadaRepository _repo;

    private static readonly Guid SomeTrabajadorId = Guid.NewGuid();
    private static readonly Guid SomeDepartamentoId = Guid.NewGuid();
    private static readonly Guid SomeUserId = Guid.NewGuid();

    // Seeded Jornada — must exist before any AsignacionJornada due to FK
    private readonly Guid _jornadaId;

    public AsignacionJornadaRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new DocFlowDbContext(options);
        _db.Database.EnsureCreated();
        _repo = new AsignacionJornadaRepository(_db);

        // Seed one Jornada so FK constraints pass in all tests
        var jornada = Jornada.Crear(Guid.NewGuid(), "Jornada Seed", SomeUserId);
        _db.Jornadas.Add(jornada);
        _db.SaveChanges();
        _jornadaId = jornada.Id;
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private AsignacionJornada CreateAsignacion(
        Guid? destinoId = null,
        NivelAsignacionJornada nivel = NivelAsignacionJornada.Trabajador,
        DateOnly? desde = null,
        DateOnly? hasta = null)
    {
        return AsignacionJornada.Crear(
            Guid.NewGuid(), _jornadaId, nivel,
            destinoId ?? SomeTrabajadorId,
            desde ?? new DateOnly(2026, 1, 1), hasta, SomeUserId);
    }

    // ─── CRUD ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddAsync_Should_Persist_AsignacionJornada()
    {
        var asignacion = CreateAsignacion();
        await _repo.AddAsync(asignacion);

        var found = await _repo.GetByIdAsync(asignacion.Id);
        found.Should().NotBeNull();
        found!.JornadaId.Should().Be(_jornadaId);
        found.Nivel.Should().Be(NivelAsignacionJornada.Trabajador);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Not_Found()
    {
        var result = await _repo.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task SaveAsync_Should_Update_FechaHasta()
    {
        var asignacion = CreateAsignacion(desde: new DateOnly(2026, 1, 1));
        await _repo.AddAsync(asignacion);

        asignacion.Finalizar(new DateOnly(2026, 6, 30));
        await _repo.SaveAsync(asignacion);

        var found = await _repo.GetByIdAsync(asignacion.Id);
        found!.FechaHasta.Should().Be(new DateOnly(2026, 6, 30));
    }

    [Fact]
    public async Task DeleteAsync_Should_Remove_Entity()
    {
        var asignacion = CreateAsignacion();
        await _repo.AddAsync(asignacion);

        await _repo.DeleteAsync(asignacion);

        var found = await _repo.GetByIdAsync(asignacion.Id);
        found.Should().BeNull();
    }

    // ─── GetByDestinoAsync ────────────────────────────────────────────────────

    [Fact]
    public async Task GetByDestinoAsync_Should_Return_All_For_Destino()
    {
        var a1 = CreateAsignacion(destinoId: SomeTrabajadorId, desde: new DateOnly(2025, 1, 1), hasta: new DateOnly(2025, 12, 31));
        var a2 = CreateAsignacion(destinoId: SomeTrabajadorId, desde: new DateOnly(2026, 1, 1));
        var other = CreateAsignacion(destinoId: Guid.NewGuid());
        await _repo.AddAsync(a1);
        await _repo.AddAsync(a2);
        await _repo.AddAsync(other);

        var results = await _repo.GetByDestinoAsync(NivelAsignacionJornada.Trabajador, SomeTrabajadorId);

        results.Should().HaveCount(2);
        results.Should().OnlyContain(a => a.DestinoId == SomeTrabajadorId);
    }

    // ─── GetSolapadasAsync ────────────────────────────────────────────────────

    [Fact]
    public async Task GetSolapadasAsync_Should_Return_Overlapping_Assignments()
    {
        // existing: Jan 1 – Jun 30, 2026
        var existing = CreateAsignacion(
            desde: new DateOnly(2026, 1, 1),
            hasta: new DateOnly(2026, 6, 30));
        await _repo.AddAsync(existing);

        // new: May 1 – Dec 31 — overlaps
        var solapadas = await _repo.GetSolapadasAsync(
            NivelAsignacionJornada.Trabajador, SomeTrabajadorId,
            new DateOnly(2026, 5, 1), new DateOnly(2026, 12, 31), exceptId: null);

        solapadas.Should().ContainSingle();
    }

    [Fact]
    public async Task GetSolapadasAsync_Should_Not_Return_Non_Overlapping()
    {
        // existing: Jan 1 – Mar 31
        var existing = CreateAsignacion(
            desde: new DateOnly(2026, 1, 1),
            hasta: new DateOnly(2026, 3, 31));
        await _repo.AddAsync(existing);

        // new: Apr 1 onward — no overlap
        var solapadas = await _repo.GetSolapadasAsync(
            NivelAsignacionJornada.Trabajador, SomeTrabajadorId,
            new DateOnly(2026, 4, 1), null, exceptId: null);

        solapadas.Should().BeEmpty();
    }

    [Fact]
    public async Task GetSolapadasAsync_Should_Exclude_ExceptId()
    {
        // same entity — editing it should not flag itself as overlap
        var existing = CreateAsignacion(
            desde: new DateOnly(2026, 1, 1),
            hasta: new DateOnly(2026, 6, 30));
        await _repo.AddAsync(existing);

        var solapadas = await _repo.GetSolapadasAsync(
            NivelAsignacionJornada.Trabajador, SomeTrabajadorId,
            new DateOnly(2026, 3, 1), new DateOnly(2026, 9, 30),
            exceptId: existing.Id);

        solapadas.Should().BeEmpty();
    }

    [Fact]
    public async Task GetSolapadasAsync_Should_Return_OpenEnded_Overlap()
    {
        // existing open-ended from Jan 1
        var existing = CreateAsignacion(desde: new DateOnly(2026, 1, 1));
        await _repo.AddAsync(existing);

        // new: Jul 1 onward — overlaps open-ended
        var solapadas = await _repo.GetSolapadasAsync(
            NivelAsignacionJornada.Trabajador, SomeTrabajadorId,
            new DateOnly(2026, 7, 1), null, exceptId: null);

        solapadas.Should().ContainSingle();
    }

    // ─── GetListAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetListAsync_Should_Return_All_With_Paging()
    {
        for (var i = 0; i < 5; i++)
            await _repo.AddAsync(CreateAsignacion(destinoId: Guid.NewGuid()));

        var (items, total) = await _repo.GetListAsync(
            new AsignacionJornadaFilters(Page: 1, PageSize: 3));

        total.Should().Be(5);
        items.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetListAsync_Should_Filter_SoloVigentes()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var vigente = CreateAsignacion(
            destinoId: Guid.NewGuid(),
            desde: today.AddDays(-30));
        var vencida = CreateAsignacion(
            destinoId: Guid.NewGuid(),
            desde: today.AddDays(-60),
            hasta: today.AddDays(-1));
        await _repo.AddAsync(vigente);
        await _repo.AddAsync(vencida);

        var (items, total) = await _repo.GetListAsync(
            new AsignacionJornadaFilters(SoloVigentes: true, Page: 1, PageSize: 20));

        total.Should().Be(1);
        items.Should().OnlyContain(a => a.FechaHasta == null || a.FechaHasta >= today);
    }

    // ─── GetAsignacionAplicableAsync (cascade) ────────────────────────────────

    [Fact]
    public async Task GetAsignacionAplicable_Should_Return_Trabajador_Level_When_Active()
    {
        var trabajadorId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var trabajadorAsig = AsignacionJornada.Crear(
            Guid.NewGuid(), _jornadaId, NivelAsignacionJornada.Trabajador,
            trabajadorId, today.AddDays(-10), null, SomeUserId);
        var deptAsig = AsignacionJornada.Crear(
            Guid.NewGuid(), _jornadaId, NivelAsignacionJornada.Departamento,
            departamentoId, today.AddDays(-30), null, SomeUserId);

        await _repo.AddAsync(trabajadorAsig);
        await _repo.AddAsync(deptAsig);

        var result = await _repo.GetAsignacionAplicableAsync(trabajadorId, departamentoId, today);

        result.Should().NotBeNull();
        result!.Nivel.Should().Be(NivelAsignacionJornada.Trabajador);
        result.DestinoId.Should().Be(trabajadorId);
    }

    [Fact]
    public async Task GetAsignacionAplicable_Should_Fallback_To_Departamento_When_No_Trabajador()
    {
        var trabajadorId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var deptAsig = AsignacionJornada.Crear(
            Guid.NewGuid(), _jornadaId, NivelAsignacionJornada.Departamento,
            departamentoId, today.AddDays(-30), null, SomeUserId);
        await _repo.AddAsync(deptAsig);

        var result = await _repo.GetAsignacionAplicableAsync(trabajadorId, departamentoId, today);

        result.Should().NotBeNull();
        result!.Nivel.Should().Be(NivelAsignacionJornada.Departamento);
        result.DestinoId.Should().Be(departamentoId);
    }

    [Fact]
    public async Task GetAsignacionAplicable_Should_Return_Null_When_No_Active_Assignment()
    {
        var trabajadorId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var result = await _repo.GetAsignacionAplicableAsync(trabajadorId, departamentoId, today);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAsignacionAplicable_Should_Ignore_Expired_Trabajador_Assignment()
    {
        var trabajadorId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // expired trabajador assignment
        var expiredTrabajador = AsignacionJornada.Crear(
            Guid.NewGuid(), _jornadaId, NivelAsignacionJornada.Trabajador,
            trabajadorId, today.AddDays(-60), today.AddDays(-1), SomeUserId);

        // active departamento assignment
        var activeDept = AsignacionJornada.Crear(
            Guid.NewGuid(), _jornadaId, NivelAsignacionJornada.Departamento,
            departamentoId, today.AddDays(-30), null, SomeUserId);

        await _repo.AddAsync(expiredTrabajador);
        await _repo.AddAsync(activeDept);

        var result = await _repo.GetAsignacionAplicableAsync(trabajadorId, departamentoId, today);

        result.Should().NotBeNull();
        result!.Nivel.Should().Be(NivelAsignacionJornada.Departamento);
    }
}
