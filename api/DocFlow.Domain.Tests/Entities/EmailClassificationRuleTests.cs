using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class EmailClassificationRuleTests
{
    [Fact]
    public void Crear_ShouldSetRuleFields_AndActiveByDefault()
    {
        var id = Guid.NewGuid();
        var cuentaId = Guid.NewGuid();
        var departamentoId = Guid.NewGuid();

        var rule = EmailClassificationRule.Crear(
            id,
            cuentaId,
            "Oficios alcaldía",
            TipoReglaEmail.AsuntoContiene,
            "oficio",
            TipoFormato.OFI,
            orden: 10,
            departamentoId);

        rule.Id.Should().Be(id);
        rule.CuentaId.Should().Be(cuentaId);
        rule.Nombre.Should().Be("Oficios alcaldía");
        rule.Tipo.Should().Be(TipoReglaEmail.AsuntoContiene);
        rule.Valor.Should().Be("oficio");
        rule.Formato.Should().Be(TipoFormato.OFI);
        rule.Orden.Should().Be(10);
        rule.DepartamentoDestinoId.Should().Be(departamentoId);
        rule.Activa.Should().BeTrue();
    }

    [Fact]
    public void Desactivar_ShouldIgnoreRule()
    {
        var rule = CreateRule(orden: 1);

        rule.Desactivar();

        rule.Activa.Should().BeFalse();
    }

    [Fact]
    public void Activar_ShouldReactivateRule()
    {
        var rule = CreateRule(orden: 1);
        rule.Desactivar();

        rule.Activar();

        rule.Activa.Should().BeTrue();
    }

    [Fact]
    public void Reordenar_ShouldUpdateOrden_ForFirstMatchPriority()
    {
        var rule = CreateRule(orden: 20);

        rule.Reordenar(1);

        rule.Orden.Should().Be(1);
    }

    [Fact]
    public void OrderedActiveRules_ShouldPutLowestOrdenFirst()
    {
        var first = CreateRule(orden: 1);
        var second = CreateRule(orden: 2);
        var inactive = CreateRule(orden: 0);
        inactive.Desactivar();
        var rules = new[] { second, inactive, first };

        var ordered = rules.Where(r => r.Activa).OrderBy(r => r.Orden).ToList();

        ordered.Should().Equal(first, second);
    }

    private static EmailClassificationRule CreateRule(int orden) => EmailClassificationRule.Crear(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Regla",
        TipoReglaEmail.AsuntoContiene,
        "oficio",
        TipoFormato.OFI,
        orden);
}
