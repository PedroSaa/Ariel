using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class BitacoraExpedienteTests
{
    [Fact]
    public void Crear_ShouldSetRequiredFields()
    {
        var expedienteId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        var entrada = BitacoraExpediente.Crear(expedienteId, usuarioId, "Creacion");

        entrada.ExpedienteId.Should().Be(expedienteId);
        entrada.UsuarioId.Should().Be(usuarioId);
        entrada.Accion.Should().Be("Creacion");
        entrada.Fecha.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        entrada.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptOptionalFields()
    {
        var entidadId = Guid.NewGuid();

        var entrada = BitacoraExpediente.Crear(
            Guid.NewGuid(), Guid.NewGuid(), "Actualizar",
            detalle: "Campo Titulo cambiado",
            entidadAfectada: "Expediente",
            entidadId: entidadId);

        entrada.Detalle.Should().Be("Campo Titulo cambiado");
        entrada.EntidadAfectada.Should().Be("Expediente");
        entrada.EntidadId.Should().Be(entidadId);
    }

    [Fact]
    public void Entries_AreAppendOnly_NoMutationMethods()
    {
        // BitacoraExpediente has no mutation methods — verify via reflection
        var methods = typeof(BitacoraExpediente).GetMethods(
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.DeclaredOnly);

        var mutatingMethods = methods.Where(m =>
            m.Name != "Crear" &&
            !m.IsSpecialName && // exclude getters/setters
            m.ReturnType == typeof(void)).ToList();

        // No public void methods besides Crear() — append-only design
        mutatingMethods.Should().BeEmpty("append-only entity should have no mutation methods beyond the factory");
    }
}
