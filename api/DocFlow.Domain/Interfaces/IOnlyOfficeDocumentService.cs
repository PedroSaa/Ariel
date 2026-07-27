namespace DocFlow.Domain.Interfaces;

public interface IOnlyOfficeDocumentService
{
    Task<byte[]> ConvertToPdfAsync(byte[] docxBytes, CancellationToken cancellationToken = default);
}
