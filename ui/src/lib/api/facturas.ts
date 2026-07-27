import http from '../http';
import type {
  FacturaDetalleDto,
  FacturaFilters,
  PaginatedFacturasResponse,
  PagarFacturaRequest,
  RechazarFacturaRequest,
  ValidarFacturaRequest,
  VincularFacturaRequest,
} from '../../types/factura';

export async function listFacturas(params: FacturaFilters): Promise<PaginatedFacturasResponse> {
  const cleanParams: Record<string, string | number | undefined> = {
    subBandeja: params.subBandeja,
    formato: params.formato || undefined,
    proveedor: params.proveedor || undefined,
    fechaDesde: params.fechaDesde || undefined,
    fechaHasta: params.fechaHasta || undefined,
    estado: params.estado || undefined,
    page: params.page,
    pageSize: params.pageSize,
  };

  Object.keys(cleanParams).forEach((key) => cleanParams[key] === undefined && delete cleanParams[key]);

  const { data } = await http.get<PaginatedFacturasResponse>('/facturas', { params: cleanParams });
  return data;
}

export async function getFactura(id: string): Promise<FacturaDetalleDto> {
  const { data } = await http.get<FacturaDetalleDto>(`/facturas/${id}`);
  return data;
}

export async function validarFactura(id: string, req: ValidarFacturaRequest): Promise<FacturaDetalleDto> {
  const { data } = await http.post<FacturaDetalleDto>(`/facturas/${id}/validar`, req);
  return data;
}

export async function aprobarFactura(id: string): Promise<FacturaDetalleDto> {
  const { data } = await http.post<FacturaDetalleDto>(`/facturas/${id}/aprobar`);
  return data;
}

export async function rechazarFactura(id: string, req: RechazarFacturaRequest): Promise<FacturaDetalleDto> {
  const { data } = await http.post<FacturaDetalleDto>(`/facturas/${id}/rechazar`, req);
  return data;
}

export async function pagarFactura(id: string, req: PagarFacturaRequest): Promise<FacturaDetalleDto> {
  const { data } = await http.post<FacturaDetalleDto>(`/facturas/${id}/pagar`, req);
  return data;
}

export async function vincularFactura(id: string, req: VincularFacturaRequest): Promise<FacturaDetalleDto> {
  const { data } = await http.post<FacturaDetalleDto>(`/facturas/${id}/vincular`, req);
  return data;
}
