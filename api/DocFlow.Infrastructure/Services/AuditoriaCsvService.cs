using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using DocFlow.Application.Admin.Auditoria.DTOs;
using DocFlow.Application.Admin.Auditoria.Interfaces;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Generates CSV from audit log entries using CsvHelper.
/// </summary>
public class AuditoriaCsvService : IAuditoriaCsvService
{
    public byte[] GenerateCsv(IReadOnlyList<RegistroAuditoriaDto> registros)
    {
        using var ms = new MemoryStream();
        using var writer = new StreamWriter(ms, Encoding.UTF8);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ",",
            HasHeaderRecord = true,
        });

        // Write header
        csv.WriteField("Id");
        csv.WriteField("UsuarioId");
        csv.WriteField("Accion");
        csv.WriteField("Entidad");
        csv.WriteField("EntidadId");
        csv.WriteField("Detalle");
        csv.WriteField("CreadoEn");
        csv.NextRecord();

        // Write data rows
        foreach (var r in registros)
        {
            csv.WriteField(r.Id.ToString());
            csv.WriteField(r.UsuarioId.ToString());
            csv.WriteField(r.Accion);
            csv.WriteField(r.Entidad);
            csv.WriteField(r.EntidadId);
            csv.WriteField(r.Detalle ?? string.Empty);
            csv.WriteField(r.CreadoEn.ToString("O"));
            csv.NextRecord();
        }

        writer.Flush();
        return ms.ToArray();
    }
}
