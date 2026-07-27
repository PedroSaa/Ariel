import http from '../http';
import type {
  HistorialMarcajesParams,
  MarcajeItem,
  PaginatedResumenEquipoMarcajesResponse,
  PaginatedMarcajesResponse,
  RegistrarMarcajeRequest,
  ResumenEquipoMarcajesParams,
} from '../../types/marcajes';

export async function registrarMarcaje(
  request: RegistrarMarcajeRequest,
): Promise<MarcajeItem> {
  const { data } = await http.post<MarcajeItem>('/marcajes', request);
  return data;
}

export async function getMarcajesHoy(): Promise<MarcajeItem[]> {
  const { data } = await http.get<MarcajeItem[]>('/marcajes/hoy');
  return data;
}

export async function getMarcajesHistorial(
  params: HistorialMarcajesParams = {},
): Promise<PaginatedMarcajesResponse> {
  const cleanParams: Record<string, number | undefined> = {
    pageNumber: params.pageNumber,
    pageSize: params.pageSize,
  };

  Object.keys(cleanParams).forEach((key) => {
    if (cleanParams[key] === undefined) {
      delete cleanParams[key];
    }
  });

  const { data } = await http.get<PaginatedMarcajesResponse>('/marcajes/historial', {
    params: cleanParams,
  });

  return data;
}

export async function getResumenEquipoMarcajes(
  params: ResumenEquipoMarcajesParams,
): Promise<PaginatedResumenEquipoMarcajesResponse> {
  const cleanParams: Record<string, number | string | undefined> = {
    departamentoId: params.departamentoId,
    fecha: params.fecha,
    pageNumber: params.pageNumber,
    pageSize: params.pageSize,
  };

  Object.keys(cleanParams).forEach((key) => {
    if (cleanParams[key] === undefined) {
      delete cleanParams[key];
    }
  });

  const { data } = await http.get<PaginatedResumenEquipoMarcajesResponse>('/marcajes/equipo/resumen', {
    params: cleanParams,
  });

  return data;
}
