import http from '../http';
import type { DocumentoSearchFilters, PaginatedSearchResult } from '../../types/search';
import type {
  DocumentoDetalle,
  CrearTareaDocumentoRequest,
  ResponderTareaDocumentoRequest,
  CompletarTareaDocumentoRequest,
} from '../../types/bandeja';
import type { CrearDocumentoRequest, DocumentoCreadoResponse } from '../../types/documento';

export async function createDocumento(
  req: CrearDocumentoRequest,
): Promise<DocumentoCreadoResponse> {
  const { data } = await http.post<DocumentoCreadoResponse>('/documentos', req);
  return data;
}

export async function searchDocumentos(
  filtros: DocumentoSearchFilters,
): Promise<PaginatedSearchResult> {
  const params: Record<string, string | number | undefined> = {
    pagina: filtros.pagina,
    tamanoPagina: filtros.tamanoPagina,
    remitente: filtros.remitente,
    destinatario: filtros.destinatario,
    estado: filtros.estado,
    departamento: filtros.departamento,
    fechaDesde: filtros.fechaDesde,
    fechaHasta: filtros.fechaHasta,
    formato: filtros.formato,
    materia: filtros.materia,
    busqueda: filtros.busqueda,
    sort: filtros.sort,
    dir: filtros.dir,
  };

  Object.keys(params).forEach((k) => params[k] === undefined && delete params[k]);

  const { data } = await http.get<PaginatedSearchResult>('/documentos', { params });
  return data;
}

export async function getDocumentoDetalle(id: string): Promise<DocumentoDetalle> {
  const { data } = await http.get<DocumentoDetalle>(`/documentos/${id}`);
  return data;
}

export async function createDocumentoTarea(
  id: string,
  req: CrearTareaDocumentoRequest,
): Promise<{ id: string }> {
  const { data } = await http.post<{ id: string }>(`/documentos/${id}/tareas`, req);
  return data;
}

export async function updateDocumentoTarea(
  id: string,
  tareaId: string,
  req: CrearTareaDocumentoRequest,
): Promise<void> {
  await http.put(`/documentos/${id}/tareas/${tareaId}`, req);
}

export async function responderDocumentoTarea(
  id: string,
  tareaId: string,
  req: ResponderTareaDocumentoRequest,
): Promise<void> {
  await http.put(`/documentos/${id}/tareas/${tareaId}/responder`, req);
}

export async function completarDocumentoTarea(
  id: string,
  tareaId: string,
  req: CompletarTareaDocumentoRequest = {},
): Promise<void> {
  await http.put(`/documentos/${id}/tareas/${tareaId}/completar`, req);
}

export async function anularDocumentoTarea(
  id: string,
  tareaId: string,
): Promise<void> {
  await http.put(`/documentos/${id}/tareas/${tareaId}/anular`);
}

export async function exportDocumentos(
  format: 'xlsx' | 'pdf',
  filtros: DocumentoSearchFilters,
): Promise<Blob> {
  const params: Record<string, string | number | undefined> = {
    format,
    remitente: filtros.remitente,
    destinatario: filtros.destinatario,
    estado: filtros.estado,
    departamento: filtros.departamento,
    fechaDesde: filtros.fechaDesde,
    fechaHasta: filtros.fechaHasta,
    formato: filtros.formato,
    materia: filtros.materia,
    sort: filtros.sort,
    dir: filtros.dir,
  };

  Object.keys(params).forEach((k) => params[k] === undefined && delete params[k]);

  const { data } = await http.get<Blob>('/documentos/export', {
    params,
    responseType: 'blob',
  });
  return data;
}

export function downloadFile(blob: Blob, filename: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(url);
}
