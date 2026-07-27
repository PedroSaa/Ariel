using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects.RRHH;

namespace DocFlow.Application.RRHH.Services;

/// <summary>
/// Pure, stateless calculator for daily jornada compliance.
/// All inputs must already be in local time (Chile) so this class has zero I/O
/// and is fully unit-testable without infrastructure dependencies.
/// </summary>
public static class CalculadoraCumplimientoJornada
{
    /// <summary>
    /// Computes daily compliance metrics from an ordered list of (local time, tipo) mark pairs
    /// and the applicable <see cref="JornadaBloque"/> for that day.
    /// </summary>
    /// <param name="marcajes">
    ///   Ordered list of (LocalTime, TipoMarcaje) pairs for the employee on this day.
    ///   Already converted to Chile local time by the caller.
    /// </param>
    /// <param name="bloque">
    ///   The bloque for the weekday, or <c>null</c> when no assignment / no bloque exists.
    /// </param>
    /// <param name="toleranciaAtrasoMinutos">
    ///   Tolerance window from <see cref="DocFlow.Domain.Entities.RRHH.Jornada.ToleranciaAtrasoMinutos"/>.
    /// </param>
    public static CumplimientoCalcResult Calcular(
        IReadOnlyList<(TimeOnly HoraLocal, TipoMarcaje Tipo)> marcajes,
        JornadaBloque? bloque,
        int toleranciaAtrasoMinutos)
    {
        // ── SinJornada ────────────────────────────────────────────────────────
        if (bloque is null)
        {
            return new CumplimientoCalcResult(
                MinutosTrabajados: 0,
                MinutosEsperados: 0,
                AtrasoMinutos: 0,
                SalidaAnticipadaMinutos: 0,
                ConAtraso: false,
                Estado: EstadoCumplimiento.SinJornada);
        }

        // ── SinMarcas ─────────────────────────────────────────────────────────
        if (marcajes.Count == 0)
        {
            return new CumplimientoCalcResult(
                MinutosTrabajados: 0,
                MinutosEsperados: bloque.MinutosLaborales,
                AtrasoMinutos: 0,
                SalidaAnticipadaMinutos: 0,
                ConAtraso: false,
                Estado: EstadoCumplimiento.SinMarcas);
        }

        // ── Pair sequentially: Entrada → Salida → Entrada → Salida … ─────────
        var entradas = new Queue<TimeOnly>();
        int minutosTrabajados = 0;
        bool incompleta = false;
        TimeOnly? primeraEntrada = null;
        TimeOnly? ultimaSalida = null;

        foreach (var (hora, tipo) in marcajes)
        {
            if (tipo == TipoMarcaje.Entrada)
            {
                entradas.Enqueue(hora);
                primeraEntrada ??= hora;
            }
            else // Salida
            {
                if (entradas.Count > 0)
                {
                    var entrada = entradas.Dequeue();
                    minutosTrabajados += (int)(hora - entrada).TotalMinutes;
                    ultimaSalida = hora;
                }
                // Salida without a preceding Entrada is ignored (defensive)
            }
        }

        // If any Entrada remains unmatched → the last person is still "in"
        if (entradas.Count > 0)
            incompleta = true;

        // ── Estado ────────────────────────────────────────────────────────────
        // Completa ONLY if there was at least one completed Entrada→Salida pair
        // AND no unmatched Entrada remains. A day with only Salida marks (no pair
        // ever formed) yields primeraEntrada=null or ultimaSalida=null → Incompleta.
        var estado = (!incompleta && primeraEntrada is not null && ultimaSalida is not null)
            ? EstadoCumplimiento.Completa
            : EstadoCumplimiento.Incompleta;

        // ── Atraso ────────────────────────────────────────────────────────────
        int atrasoMinutos = 0;
        if (primeraEntrada.HasValue && primeraEntrada.Value > bloque.HoraInicio)
            atrasoMinutos = (int)(primeraEntrada.Value - bloque.HoraInicio).TotalMinutes;

        bool conAtraso = atrasoMinutos > toleranciaAtrasoMinutos;

        // ── Salida anticipada ─────────────────────────────────────────────────
        int salidaAnticipadaMinutos = 0;
        if (!incompleta && ultimaSalida.HasValue && ultimaSalida.Value < bloque.HoraFin)
            salidaAnticipadaMinutos = (int)(bloque.HoraFin - ultimaSalida.Value).TotalMinutes;

        return new CumplimientoCalcResult(
            MinutosTrabajados: minutosTrabajados,
            MinutosEsperados: bloque.MinutosLaborales,
            AtrasoMinutos: atrasoMinutos,
            SalidaAnticipadaMinutos: salidaAnticipadaMinutos,
            ConAtraso: conAtraso,
            Estado: estado);
    }
}
