using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class EmailClassificationService : IEmailClassificationService
{
    public EmailClassificationResult Classify(
        EmailInboxItem item,
        IReadOnlyList<EmailClassificationRule> reglas)
    {
        var match = reglas
            .Where(r => r.Activa)
            .OrderBy(r => r.Orden)
            .ThenBy(r => r.CreadoEn)
            .FirstOrDefault(r => Matches(r, item));

        return match is null
            ? new EmailClassificationResult(TipoFormato.MEM, null, null)
            : new EmailClassificationResult(match.Formato, match.DepartamentoDestinoId, match.Id);
    }

    private static bool Matches(EmailClassificationRule regla, EmailInboxItem item)
    {
        return regla.Tipo switch
        {
            TipoReglaEmail.DominioRemitente => MatchesSenderDomain(item.From, regla.Valor),
            TipoReglaEmail.AsuntoContiene => item.Subject.Contains(regla.Valor, StringComparison.OrdinalIgnoreCase),
            TipoReglaEmail.ExtensionAdjunto => item.Attachments.Any(a =>
                a.FileName.EndsWith(regla.Valor, StringComparison.OrdinalIgnoreCase) ||
                Path.GetExtension(a.FileName).Equals(regla.Valor, StringComparison.OrdinalIgnoreCase)),
            _ => false,
        };
    }

    private static bool MatchesSenderDomain(string from, string expectedDomain)
    {
        var atIndex = from.LastIndexOf('@');
        if (atIndex < 0 || atIndex == from.Length - 1)
            return false;

        var actualDomain = from[(atIndex + 1)..].Trim('>', ' ', '\t');
        var normalizedExpected = expectedDomain.Trim().TrimStart('@');

        return actualDomain.Equals(normalizedExpected, StringComparison.OrdinalIgnoreCase);
    }
}
