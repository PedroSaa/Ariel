import http from '../http';
import type {
  ExpedienteItem,
  ExpedienteDetalle,
  Hito,
  TareaExpediente,
  BitacoraItem,
  TreeNode,
  CambioCampo,
  PaginatedExpedientes,
  PaginatedBitacora,
  CrearExpedienteRequest,
  ActualizarExpedienteRequest,
  ExpedienteDocumentoRequest,
  CrearHitoRequest,
  ActualizarHitoRequest,
  CrearTareaRequest,
} from '../../types/expediente';

// ─── Expedientes CRUD ────────────────────────────────────────────────────

export async function getExpedientes(params: {
  busqueda?: string;
  estado?: string;
  tipo?: string;
  departamentoId?: string;
  responsableId?: string;
  fechaDesde?: string;
  fechaHasta?: string;
  sortColumn?: string;
  sortDirection?: string;
  pagina?: number;
  tamanoPagina?: number;
}): Promise<PaginatedExpedientes> {
  const cleanParams: Record<string, string | number | undefined> = { ...params };
  Object.keys(cleanParams).forEach(
    (k) => cleanParams[k] === undefined && delete cleanParams[k],
  );
  const { data } = await http.get<PaginatedExpedientes>('/expedientes', {
    params: cleanParams,
  });
  return data;
}

export async function getExpediente(id: string): Promise<ExpedienteDetalle> {
  const { data } = await http.get<ExpedienteDetalle>(`/expedientes/${id}`);
  return data;
}

export async function createExpediente(
  req: CrearExpedienteRequest,
): Promise<{ id: string }> {
  const { data } = await http.post<{ id: string }>('/expedientes', req);
  return data;
}

export async function updateExpediente(
  id: string,
  req: ActualizarExpedienteRequest,
): Promise<void> {
  await http.put(`/expedientes/${id}`, req);
}

// ─── Documentos ──────────────────────────────────────────────────────────

export async function addDocumentoToExpediente(
  id: string,
  req: ExpedienteDocumentoRequest,
): Promise<void> {
  await http.post(`/expedientes/${id}/documentos`, req);
}

export async function removeDocumentoFromExpediente(
  id: string,
  docId: string,
): Promise<void> {
  await http.delete(`/expedientes/${id}/documentos/${docId}`);
}

// ─── Hitos ───────────────────────────────────────────────────────────────

export async function getHitos(id: string): Promise<Hito[]> {
  const { data } = await http.get<Hito[]>(`/expedientes/${id}/hitos`);
  return data;
}

export async function createHito(
  id: string,
  req: CrearHitoRequest,
): Promise<{ id: string }> {
  const { data } = await http.post<{ id: string }>(
    `/expedientes/${id}/hitos`,
    req,
  );
  return data;
}

export async function updateHito(
  id: string,
  hitoId: string,
  req: ActualizarHitoRequest,
): Promise<void> {
  await http.put(`/expedientes/${id}/hitos/${hitoId}`, req);
}

// ─── Tree ────────────────────────────────────────────────────────────────

export async function getTree(id: string): Promise<TreeNode[]> {
  const { data } = await http.get<TreeNode[]>(`/expedientes/${id}/tree`);
  return data;
}

// ─── Bitácora ────────────────────────────────────────────────────────────

export async function getBitacora(
  id: string,
  params?: {
    desde?: string;
    hasta?: string;
    pagina?: number;
    tamanoPagina?: number;
  },
): Promise<PaginatedBitacora> {
  const cleanParams: Record<string, string | number | undefined> = {
    ...params,
  };
  Object.keys(cleanParams).forEach(
    (k) => cleanParams[k] === undefined && delete cleanParams[k],
  );
  const { data } = await http.get<PaginatedBitacora>(
    `/expedientes/${id}/bitacora`,
    { params: cleanParams },
  );
  return data;
}

// ─── Historial ───────────────────────────────────────────────────────────

export async function getHistorial(id: string): Promise<CambioCampo[]> {
  const { data } = await http.get<CambioCampo[]>(
    `/expedientes/${id}/historial`,
  );
  return data;
}

// ─── Tareas ──────────────────────────────────────────────────────────────

export async function addTarea(
  id: string,
  req: CrearTareaRequest,
): Promise<{ id: string }> {
  const { data } = await http.post<{ id: string }>(
    `/expedientes/${id}/tareas`,
    req,
  );
  return data;
}

export async function completarTarea(
  id: string,
  tareaId: string,
): Promise<void> {
  await http.put(`/expedientes/${id}/tareas/${tareaId}/completar`);
}
