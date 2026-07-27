using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class FirmaTicketTests
{
    private static FirmaTicket CrearTicket(DateTime? refTime = null) =>
        FirmaTicket.Crear(Guid.NewGuid(), Guid.NewGuid(), externalTicketId: "ext-001", refTime: refTime);

    // ── Factory ─────────────────────────────────────────────────────────────

    [Fact]
    public void Crear_DebeInicializarEstadoEnPendiente()
    {
        var ticket = CrearTicket();

        ticket.Estado.Should().Be(EstadoFirma.Pendiente);
    }

    [Fact]
    public void Crear_DebeAsignarCamposCorrectamente()
    {
        var documentoId = Guid.NewGuid();
        var solicitadoPor = Guid.NewGuid();
        var refTime = new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        var ticket = FirmaTicket.Crear(documentoId, solicitadoPor, "ext-abc", refTime);

        ticket.Id.Should().NotBeEmpty();
        ticket.DocumentoId.Should().Be(documentoId);
        ticket.SolicitadoPor.Should().Be(solicitadoPor);
        ticket.ExternalTicketId.Should().Be("ext-abc");
        ticket.FechaSolicitud.Should().Be(refTime);
        ticket.FechaValidacion.Should().BeNull();
        ticket.Observacion.Should().BeNull();
    }

    // ── IniciarProceso ───────────────────────────────────────────────────────

    [Fact]
    public void IniciarProceso_DesdeEstadoPendiente_DebeTransicionarAEnProceso()
    {
        var ticket = CrearTicket();

        ticket.IniciarProceso();

        ticket.Estado.Should().Be(EstadoFirma.EnProceso);
    }

    [Fact]
    public void IniciarProceso_DesdeEstadoEnProceso_DebeLanzarExcepcion()
    {
        var ticket = CrearTicket();
        ticket.IniciarProceso();

        var act = () => ticket.IniciarProceso();

        act.Should().Throw<InvalidOperationException>();
    }

    // ── Firmar ───────────────────────────────────────────────────────────────

    [Fact]
    public void Firmar_DesdeEstadoPendiente_DebeTransicionarAFirmado()
    {
        var ticket = CrearTicket();
        var fechaValidacion = DateTime.UtcNow;

        ticket.Firmar(fechaValidacion);

        ticket.Estado.Should().Be(EstadoFirma.Firmado);
        ticket.FechaValidacion.Should().Be(fechaValidacion);
    }

    [Fact]
    public void Firmar_DesdeEstadoEnProceso_DebeTransicionarAFirmado()
    {
        var ticket = CrearTicket();
        ticket.IniciarProceso();

        ticket.Firmar(DateTime.UtcNow);

        ticket.Estado.Should().Be(EstadoFirma.Firmado);
    }

    [Fact]
    public void Firmar_DesdeEstadoTerminalFirmado_DebeLanzarExcepcion()
    {
        var ticket = CrearTicket();
        ticket.Firmar(DateTime.UtcNow);

        var act = () => ticket.Firmar(DateTime.UtcNow);

        act.Should().Throw<InvalidOperationException>();
    }

    // ── Rechazar ─────────────────────────────────────────────────────────────

    [Fact]
    public void Rechazar_DesdeEstadoPendiente_DebeTransicionarARechadazo()
    {
        var ticket = CrearTicket();

        ticket.Rechazar("Firma no válida");

        ticket.Estado.Should().Be(EstadoFirma.Rechazado);
        ticket.Observacion.Should().Be("Firma no válida");
    }

    [Fact]
    public void Rechazar_DesdeEstadoEnProceso_DebeTransicionarARechazado()
    {
        var ticket = CrearTicket();
        ticket.IniciarProceso();

        ticket.Rechazar("Rechazado por operador");

        ticket.Estado.Should().Be(EstadoFirma.Rechazado);
    }

    [Fact]
    public void Rechazar_DesdeEstadoTerminalRechazado_DebeLanzarExcepcion()
    {
        var ticket = CrearTicket();
        ticket.Rechazar("Primera vez");

        var act = () => ticket.Rechazar("Segunda vez");

        act.Should().Throw<InvalidOperationException>();
    }

    // ── Expirar ──────────────────────────────────────────────────────────────

    [Fact]
    public void Expirar_DesdeEstadoPendiente_DebeTransicionarAExpirado()
    {
        var ticket = CrearTicket();

        ticket.Expirar();

        ticket.Estado.Should().Be(EstadoFirma.Expirado);
    }

    [Fact]
    public void Expirar_DesdeEstadoEnProceso_DebeTransicionarAExpirado()
    {
        var ticket = CrearTicket();
        ticket.IniciarProceso();

        ticket.Expirar();

        ticket.Estado.Should().Be(EstadoFirma.Expirado);
    }

    [Fact]
    public void Expirar_DesdeEstadoTerminalExpirado_DebeLanzarExcepcion()
    {
        var ticket = CrearTicket();
        ticket.Expirar();

        var act = () => ticket.Expirar();

        act.Should().Throw<InvalidOperationException>();
    }

    // ── Guards en estados terminales ─────────────────────────────────────────

    [Theory]
    [InlineData("firmar")]
    [InlineData("rechazar")]
    [InlineData("expirar")]
    public void Transiciones_DesdeEstadoFirmado_DebeLanzarExcepcion(string transicion)
    {
        var ticket = CrearTicket();
        ticket.Firmar(DateTime.UtcNow);

        Action act = transicion switch
        {
            "firmar"   => () => ticket.Firmar(DateTime.UtcNow),
            "rechazar" => () => ticket.Rechazar("obs"),
            "expirar"  => () => ticket.Expirar(),
            _          => () => throw new ArgumentOutOfRangeException()
        };

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData("firmar")]
    [InlineData("rechazar")]
    [InlineData("expirar")]
    public void Transiciones_DesdeEstadoRechazado_DebeLanzarExcepcion(string transicion)
    {
        var ticket = CrearTicket();
        ticket.Rechazar("rechazado");

        Action act = transicion switch
        {
            "firmar"   => () => ticket.Firmar(DateTime.UtcNow),
            "rechazar" => () => ticket.Rechazar("obs"),
            "expirar"  => () => ticket.Expirar(),
            _          => () => throw new ArgumentOutOfRangeException()
        };

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData("firmar")]
    [InlineData("rechazar")]
    [InlineData("expirar")]
    public void Transiciones_DesdeEstadoExpirado_DebeLanzarExcepcion(string transicion)
    {
        var ticket = CrearTicket();
        ticket.Expirar();

        Action act = transicion switch
        {
            "firmar"   => () => ticket.Firmar(DateTime.UtcNow),
            "rechazar" => () => ticket.Rechazar("obs"),
            "expirar"  => () => ticket.Expirar(),
            _          => () => throw new ArgumentOutOfRangeException()
        };

        act.Should().Throw<InvalidOperationException>();
    }

    // ── EnsureValidable ──────────────────────────────────────────────────────

    [Fact]
    public void EnsureValidable_DesdeEstadoPendiente_NoDebeLanzarExcepcion()
    {
        var ticket = CrearTicket();

        var act = () => ticket.EnsureValidable();

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureValidable_DesdeEstadoFirmado_DebeLanzarExcepcion()
    {
        var ticket = CrearTicket();
        ticket.Firmar(DateTime.UtcNow);

        var act = () => ticket.EnsureValidable();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Ticket no puede ser validado*");
    }
}
