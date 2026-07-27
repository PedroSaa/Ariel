import http from '../http';
import type {
  CrearOirsRequest,
  DerivarOirsRequest,
  OirsDetalleDto,
  OirsCreadaDto,
  OirsOficinaFilters,
  OirsListFilters,
  OirsTrazabilidadItemDto,
  PaginatedOirsResponse,
  ResponderOirsRequest,
} from '../../types/oirs';

function cleanParams(params: Record<string, string | number | undefined>) {
  Object.keys(params).forEach((key) => params[key] === undefined && delete params[key]);
  return params;
}

export async function listOirs(params: OirsListFilters): Promise<PaginatedOirsResponse> {
  const query = cleanParams({
    q: params.q || undefined,
    estado: params.estado || undefined,
    fechaDesde: params.fechaDesde || undefined,
    fechaHasta: params.fechaHasta || undefined,
    page: params.page,
    pageSize: params.pageSize,
  });

  const { data } = await http.get<PaginatedOirsResponse>('/oirs', { params: query });
  return data;
}

export async function listOirsOficina(params: OirsOficinaFilters): Promise<PaginatedOirsResponse> {
  const query = cleanParams({
    q: params.q || undefined,
    unidadDestinoId: params.unidadDestinoId || undefined,
    estado: params.estado || undefined,
    page: params.page,
    pageSize: params.pageSize,
  });

  const { data } = await http.get<PaginatedOirsResponse>('/oirs/oficina/bandeja', { params: query });
  return data;
}

export async function getOirs(id: string): Promise<OirsDetalleDto> {
  const { data } = await http.get<OirsDetalleDto>(`/oirs/${id}`);
  return data;
}

export async function getOirsTrazabilidad(id: string): Promise<OirsTrazabilidadItemDto[]> {
  const { data } = await http.get<OirsTrazabilidadItemDto[]>(`/oirs/${id}/trazabilidad`);
  return data;
}

export async function crearOirs(req: CrearOirsRequest): Promise<OirsCreadaDto> {
  const { data } = await http.post<OirsCreadaDto>('/oirs', req);
  return data;
}

export async function derivarOirs(id: string, req: DerivarOirsRequest): Promise<OirsDetalleDto> {
  const { data } = await http.post<OirsDetalleDto>(`/oirs/${id}/derivar`, req);
  return data;
}

export async function derivarOirsInterno(id: string, req: DerivarOirsRequest): Promise<OirsDetalleDto> {
  const { data } = await http.post<OirsDetalleDto>(`/oirs/${id}/derivar-interno`, req);
  return data;
}

export async function responderOirs(id: string, req: ResponderOirsRequest): Promise<OirsDetalleDto> {
  const { data } = await http.post<OirsDetalleDto>(`/oirs/${id}/responder`, req);
  return data;
}

export async function cerrarOirs(id: string): Promise<OirsDetalleDto> {
  const { data } = await http.post<OirsDetalleDto>(`/oirs/${id}/cerrar`);
  return data;
}
