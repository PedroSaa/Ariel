using DocFlow.Application.Despacho.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Despacho.Queries.GetAlertasPlazo;

public class GetAlertasPlazoQueryHandler : IRequestHandler<GetAlertasPlazoQuery, IReadOnlyList<AlertaPlazoDto>>
{
    private readonly IBandejaRepository _repo;

    public GetAlertasPlazoQueryHandler(IBandejaRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<AlertaPlazoDto>> Handle(GetAlertasPlazoQuery q, CancellationToken ct)
    {
        var documentos = await _repo.GetDocumentosConPlazoPendienteAsync(ct);
        var now = DateTime.UtcNow;
        var alertas = new List<AlertaPlazoDto>();

        foreach (var doc in documentos)
        {
            // Buscar el último movimiento de derivación con FechaPlazo
            var ultimoMovimientoConPlazo = doc.Movimientos
                .Where(m => m.FechaPlazo.HasValue)
                .OrderByDescending(m => m.FechaMovimiento)
                .FirstOrDefault();

            if (ultimoMovimientoConPlazo == null) continue;

            var fechaPlazo = ultimoMovimientoConPlazo.FechaPlazo!.Value;
            string tipoAlerta;
            double horasRestantes;

            if (fechaPlazo < now)
            {
                tipoAlerta = "Vencido";
                horasRestantes = -Math.Round((now - fechaPlazo).TotalHours, 1);
            }
            else if (fechaPlazo < now.AddHours(24))
            {
                tipoAlerta = "PorVencer";
                horasRestantes = Math.Round((fechaPlazo - now).TotalHours, 1);
            }
            else
            {
                continue; // Not within alert window
            }

            alertas.Add(new AlertaPlazoDto(
                doc.Id,
                doc.Numero,
                doc.Estado.ToString(),
                fechaPlazo,
                tipoAlerta,
                horasRestantes,
                doc.Materia));
        }

        return alertas.OrderBy(a => a.FechaPlazo).ToList();
    }
}
