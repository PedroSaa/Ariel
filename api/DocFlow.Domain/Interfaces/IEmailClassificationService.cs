using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

public sealed record EmailClassificationResult(
    TipoFormato Formato,
    Guid? DepartamentoDestinoId,
    Guid? ReglaId);

public interface IEmailClassificationService
{
    EmailClassificationResult Classify(
        EmailInboxItem item,
        IReadOnlyList<EmailClassificationRule> reglas);
}
