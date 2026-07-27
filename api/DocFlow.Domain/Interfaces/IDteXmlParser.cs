using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IDteXmlParser
{
    Task<ParsedFacturaDraft?> ParseAsync(string xml, CancellationToken cancellationToken = default);
}

public class ParsedFacturaDraft
{
    public Guid ProveedorId { get; init; }
    public int Folio { get; init; }
    public int TipoDte { get; init; }
    public decimal MontoTotal { get; init; }
    public DateTime FechaEmision { get; init; }
}
