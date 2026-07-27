import http from '../http';
import type {
  GenerarReporteRequest,
  ReporteDto,
} from '../../types/reporte';

// ─── Generar Reporte ────────────────────────────────────────────────────────

export async function generarReporte(
  req: GenerarReporteRequest,
): Promise<ReporteDto> {
  const { data } = await http.post<ReporteDto>('/reportes', req);
  return data;
}

// ─── Obtener Reporte ────────────────────────────────────────────────────────

export async function getReporte(id: string): Promise<ReporteDto> {
  const { data } = await http.get<ReporteDto>(`/reportes/${id}`);
  return data;
}

// ─── Descargar Reporte ──────────────────────────────────────────────────────

export async function descargarReporte(
  id: string,
  formato: 'excel' | 'pdf',
): Promise<Blob> {
  const { data } = await http.get<Blob>(`/reportes/${id}/descargar`, {
    params: { formato },
    responseType: 'blob',
  });
  return data;
}
