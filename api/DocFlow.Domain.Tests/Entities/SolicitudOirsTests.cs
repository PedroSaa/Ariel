using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class SolicitudOirsTests
{
    private static readonly DateTime Ahora = new(2026, 7, 8, 12, 0, 0, DateTimeKind.Utc);

    private static SolicitudOirs CrearSolicitud()
        => SolicitudOirs.Crear(
            "Reclamo por bache",
            "Hay un bache en la calle principal.",
            new SolicitanteInfo("Juana Vecina", "juana@example.cl", "+56911111111"),
            new CodigoSeguimientoOirs(2026, 42),
            creadoPor: Guid.Empty,
            Ahora,
            detalleIngreso: "Ingresada vía portal.");

    [Fact]
    public void Crear_StartsInRecibido_AndRecordsInitialHistory()
    {
        var solicitud = CrearSolicitud();

        solicitud.Estado.Should().Be(EstadoOIRS.Recibido);
        solicitud.CreadoEn.Should().Be(Ahora);
        solicitud.ActualizadoEn.Should().Be(Ahora);
        solicitud.Historial.Should().ContainSingle();
        solicitud.Historial.Single().Accion.Should().Be("Recibir");
        solicitud.Historial.Single().EstadoNuevo.Should().Be(nameof(EstadoOIRS.Recibido));
    }

    [Fact]
    public void Crear_WithBlankMateria_Throws()
    {
        var act = () => SolicitudOirs.Crear(
            "  ", null, new SolicitanteInfo("X"), new CodigoSeguimientoOirs(2026, 1), Guid.Empty, Ahora);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Derivar_SetsUnidadAndMovesToDerivado()
    {
        var solicitud = CrearSolicitud();
        var usuario = Guid.NewGuid();

        solicitud.Derivar("Dirección de Obras", "Corresponde a obras.", usuario, Ahora.AddHours(1));

        solicitud.Estado.Should().Be(EstadoOIRS.Derivado);
        solicitud.UnidadDestino.Should().Be("Dirección de Obras");
        solicitud.ObservacionDerivacion.Should().Be("Corresponde a obras.");
        solicitud.DerivadoPor.Should().Be(usuario);
        solicitud.DerivadoEn.Should().Be(Ahora.AddHours(1));
        solicitud.Historial.Should().Contain(h => h.Accion == "Derivar");
    }

    [Fact]
    public void DerivarInterno_RecordsInternalAction()
    {
        var solicitud = CrearSolicitud();

        solicitud.DerivarInterno("Oficina de Partes", null, Guid.NewGuid(), Ahora.AddHours(1));

        solicitud.Estado.Should().Be(EstadoOIRS.Derivado);
        solicitud.Historial.Should().Contain(h => h.Accion == "DerivarInterno");
    }

    [Fact]
    public void Responder_PersistsOfficialResponseWithReference()
    {
        var solicitud = CrearSolicitud();
        var usuario = Guid.NewGuid();

        solicitud.Responder("Se reparó el bache.", "DOC-2026-99", usuario, Ahora.AddHours(2));

        solicitud.Estado.Should().Be(EstadoOIRS.Respondido);
        solicitud.RespuestaOficial.Should().Be("Se reparó el bache.");
        solicitud.ReferenciaDocumentoRespuesta.Should().Be("DOC-2026-99");
        solicitud.RespondidoPor.Should().Be(usuario);
        solicitud.Respuestas.Should().ContainSingle();
        solicitud.Respuestas.Single().ReferenciaDocumento.Should().Be("DOC-2026-99");
    }

    [Fact]
    public void Responder_WithBlankText_Throws()
    {
        var solicitud = CrearSolicitud();

        var act = () => solicitud.Responder("   ", null, Guid.NewGuid(), Ahora);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Cerrar_MovesToCerrado()
    {
        var solicitud = CrearSolicitud();

        solicitud.Cerrar(Guid.NewGuid(), Ahora.AddHours(3), "Resuelto.");

        solicitud.Estado.Should().Be(EstadoOIRS.Cerrado);
        solicitud.CerradoEn.Should().Be(Ahora.AddHours(3));
        solicitud.Historial.Should().Contain(h => h.Accion == "Cerrar" && h.Detalle == "Resuelto.");
    }

    [Fact]
    public void OperationsOnClosedSolicitude_Throw()
    {
        var solicitud = CrearSolicitud();
        solicitud.Cerrar(Guid.NewGuid(), Ahora.AddHours(1));

        solicitud.Invoking(s => s.Responder("tarde", null, Guid.NewGuid(), Ahora.AddHours(2)))
            .Should().Throw<InvalidOperationException>();
        solicitud.Invoking(s => s.Derivar("X", null, Guid.NewGuid(), Ahora.AddHours(2)))
            .Should().Throw<InvalidOperationException>();
        solicitud.Invoking(s => s.Cerrar(Guid.NewGuid(), Ahora.AddHours(2)))
            .Should().Throw<InvalidOperationException>();
    }
}

public class CodigoSeguimientoOirsTests
{
    [Fact]
    public void Formatear_UsesCanonicalFormat()
    {
        new CodigoSeguimientoOirs(2026, 42).Formatear().Should().Be("OIRS-2026-0042");
    }

    [Theory]
    [InlineData("OIRS-2026-0042", 2026, 42)]
    [InlineData("oirs-2026-0007", 2026, 7)]
    public void TryParse_ParsesCanonicalFormat(string value, int anio, int secuencia)
    {
        var ok = CodigoSeguimientoOirs.TryParse(value, out var codigo);

        ok.Should().BeTrue();
        codigo!.Anio.Should().Be(anio);
        codigo.Secuencia.Should().Be(secuencia);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2026-0042")]
    [InlineData("OIRS-26-42")]
    public void TryParse_RejectsInvalidFormats(string? value)
    {
        CodigoSeguimientoOirs.TryParse(value, out var codigo).Should().BeFalse();
        codigo.Should().BeNull();
    }
}
