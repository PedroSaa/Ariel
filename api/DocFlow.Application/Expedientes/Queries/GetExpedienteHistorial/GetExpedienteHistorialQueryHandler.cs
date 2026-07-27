using DocFlow.Application.Expedientes.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;
using System.Text.RegularExpressions;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteHistorial;

public class GetExpedienteHistorialQueryHandler : IRequestHandler<GetExpedienteHistorialQuery, IReadOnlyList<CambioCampoDto>>
{
    private readonly IExpedienteRepository _repo;

    public GetExpedienteHistorialQueryHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<CambioCampoDto>> Handle(GetExpedienteHistorialQuery q, CancellationToken ct)
    {
        // Historial = bitácora filtrada por cambios de campo en el expediente
        var entradas = await _repo.GetBitacoraAsync(
            q.ExpedienteId,
            null,
            null,
            1,
            int.MaxValue,
            ct);

        // Filtrar entradas que son cambios de campo (Accion "Actualizar" con EntidadAfectada "Expediente")
        var cambios = entradas
            .Where(b => b.Accion == "Actualizar" && b.EntidadAfectada == "Expediente")
            .OrderBy(b => b.Fecha)
            .Select(b => ParseCambio(b))
            .Where(c => c != null)
            .Select(c => c!)
            .ToList();

        return cambios;
    }

    private static CambioCampoDto? ParseCambio(DocFlow.Domain.Entities.BitacoraExpediente entrada)
    {
        if (string.IsNullOrEmpty(entrada.Detalle))
            return null;

        // El formato del detalle es: "Campo: \"valorAnterior\" → \"valorNuevo\"" o "Campo: valorAnterior → valorNuevo"
        var match = Regex.Match(entrada.Detalle, @"^(.+?):\s*(.+?)\s*→\s*(.+)$");
        if (!match.Success)
            return null;

        var campo = match.Groups[1].Value.Trim();
        var valorAnterior = match.Groups[2].Value.Trim().Trim('"');
        var valorNuevo = match.Groups[3].Value.Trim().Trim('"');

        return new CambioCampoDto(
            campo,
            valorAnterior == "—" ? null : valorAnterior,
            valorNuevo,
            entrada.Fecha.ToString("o"),
            entrada.UsuarioId,
            entrada.Usuario?.NombreCompleto);
    }
}
