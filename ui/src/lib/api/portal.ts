import axios from 'axios';
import type {
  CrearPortalOirsRequest,
  CrearPortalOirsResult,
  OirsSeguimientoPublicoDto,
  PaginatedPortalTramitesResponse,
  PortalAccesoDto,
  PortalHomeDto,
  PortalTramiteDto,
} from '../../types/portal';

const portalHttp = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' },
});

export async function getPortalHome(): Promise<PortalHomeDto> {
  const { data } = await portalHttp.get<PortalHomeDto>('/portal/home');
  return data;
}

export async function listPortalTramites(params: { q?: string; page?: number; pageSize?: number } = {}): Promise<PaginatedPortalTramitesResponse> {
  const { data } = await portalHttp.get<PaginatedPortalTramitesResponse>('/portal/tramites', {
    params: {
      q: params.q,
      page: params.page ?? 1,
      pageSize: params.pageSize ?? 6,
    },
  });
  return data;
}

export async function getPortalTramite(id: string): Promise<PortalTramiteDto> {
  const { data } = await portalHttp.get<PortalTramiteDto>(`/portal/tramites/${encodeURIComponent(id)}`);
  return data;
}

export async function getPortalAcceso(): Promise<PortalAccesoDto> {
  const { data } = await portalHttp.get<PortalAccesoDto>('/portal/acceso');
  return data;
}

export async function crearPortalOirs(request: CrearPortalOirsRequest): Promise<CrearPortalOirsResult> {
  const { data } = await portalHttp.post<CrearPortalOirsResult>('/portal/oirs', request);
  return data;
}

export async function getPortalOirsSeguimiento(codigo: string): Promise<OirsSeguimientoPublicoDto> {
  const { data } = await portalHttp.get<OirsSeguimientoPublicoDto>(`/portal/oirs/${encodeURIComponent(codigo)}`);
  return data;
}

export default portalHttp;
