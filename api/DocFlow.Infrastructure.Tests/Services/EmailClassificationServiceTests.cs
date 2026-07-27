using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class EmailClassificationServiceTests
{
    private readonly EmailClassificationService _service = new();

    [Fact]
    public void Classify_Should_Return_First_Active_Matching_Rule()
    {
        var cuentaId = Guid.NewGuid();
        var first = EmailClassificationRule.Crear(
            Guid.NewGuid(), cuentaId, "Dominio", TipoReglaEmail.DominioRemitente,
            "municipio.cl", TipoFormato.OFI, 1);
        var second = EmailClassificationRule.Crear(
            Guid.NewGuid(), cuentaId, "Asunto", TipoReglaEmail.AsuntoContiene,
            "urgente", TipoFormato.RES, 2);
        var item = new EmailInboxItem(
            "msg-1", "Mesa <oficina@municipio.cl>", "Urgente: oficio", "body",
            DateTime.UtcNow, false, []);

        var result = _service.Classify(item, [second, first]);

        result.Formato.Should().Be(TipoFormato.OFI);
        result.ReglaId.Should().Be(first.Id);
    }

    [Fact]
    public void Classify_Should_Ignore_Inactive_Rules_And_Fallback_To_Mem()
    {
        var cuentaId = Guid.NewGuid();
        var inactive = EmailClassificationRule.Crear(
            Guid.NewGuid(), cuentaId, "Inactiva", TipoReglaEmail.AsuntoContiene,
            "memo", TipoFormato.OFI, 0);
        inactive.Desactivar();
        var item = new EmailInboxItem(
            "msg-1", "persona@example.com", "memo interno", "body",
            DateTime.UtcNow, false, []);

        var result = _service.Classify(item, [inactive]);

        result.Formato.Should().Be(TipoFormato.MEM);
        result.ReglaId.Should().BeNull();
    }
}
