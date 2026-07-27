import http from '../http';
import type {
  ArchiverItem,
  ArchiverDetalle,
  PaginatedArchivadores,
  CrearArchivadorRequest,
  PrestarRequest,
} from '../../types/archivador';

// ─── List ────────────────────────────────────────────────────────────────────

export async function getArchivadores(params: {
  anio?: number;
  mes?: number;
  estado?: string;
  busqueda?: string;
  pagina?: number;
  tamanoPagina?: number;
}): Promise<PaginatedArchivadores> {
  const cleanParams: Record<string, string | number | undefined> = { ...params };
  Object.keys(cleanParams).forEach(
    (k) => cleanParams[k] === undefined && delete cleanParams[k],
  );
  const { data } = await http.get<PaginatedArchivadores>('/archivadores', {
    params: cleanParams,
  });
  return data;
}

// ─── Detail ──────────────────────────────────────────────────────────────────

export async function getArchivador(id: string): Promise<ArchiverDetalle> {
  const { data } = await http.get<ArchiverDetalle>(`/archivadores/${id}`);
  return data;
}

// ─── Create ──────────────────────────────────────────────────────────────────

export async function createArchivador(
  req: CrearArchivadorRequest,
): Promise<{ id: string }> {
  const { data } = await http.post<{ id: string }>('/archivadores', req);
  return data;
}

// ─── Update ──────────────────────────────────────────────────────────────────

export async function updateArchivador(
  id: string,
  req: { caja?: string; descripcion?: string },
): Promise<void> {
  await http.put(`/archivadores/${id}`, req);
}

// ─── Deactivate (soft delete) ────────────────────────────────────────────────

export async function deactivateArchivador(id: string): Promise<void> {
  await http.delete(`/archivadores/${id}`);
}

// ─── Préstamo ────────────────────────────────────────────────────────────────

export async function registrarPrestamo(
  id: string,
  req: PrestarRequest,
): Promise<{ id: string }> {
  const { data } = await http.post<{ id: string }>(
    `/archivadores/${id}/prestamo`,
    req,
  );
  return data;
}

// ─── Devolución ──────────────────────────────────────────────────────────────

export async function registrarDevolucion(id: string): Promise<void> {
  await http.post(`/archivadores/${id}/devolucion`);
}
