import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  generarReporte,
  getReporte,
  descargarReporte,
} from '../lib/api/reportes';
import type {
  GenerarReporteRequest,
} from '../types/reporte';

// ─── Generar Reporte (mutation) ─────────────────────────────────────────────

export function useGenerarReporte() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: GenerarReporteRequest) => generarReporte(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['reportes'] });
    },
  });
}

// ─── Obtener Reporte (query) ────────────────────────────────────────────────

export function useGetReporte(id: string | null) {
  return useQuery({
    queryKey: ['reportes', id],
    queryFn: () => getReporte(id!),
    enabled: !!id,
  });
}

// ─── Descargar Reporte (mutation with file download) ────────────────────────

export function useDescargarReporte() {
  return useMutation({
    mutationFn: async ({
      id,
      formato,
      filename,
    }: {
      id: string;
      formato: 'excel' | 'pdf';
      filename: string;
    }) => {
      const blob = await descargarReporte(id, formato);
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = filename;
      document.body.appendChild(a);
      a.click();
      a.remove();
      window.URL.revokeObjectURL(url);
    },
  });
}
