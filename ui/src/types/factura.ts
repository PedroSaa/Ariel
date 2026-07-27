export type FacturaSubBandeja =
  | 'recibidas'
  | 'por-validar'
  | 'en-revision'
  | 'aprobadas'
  | 'rechazadas'
  | 'pagadas';

export type FacturaEstado = 'Recibido' | 'Validado' | 'Revision' | 'Aprobado' | 'Rechazado' | 'Pagado';

export interface FacturaFilters {
  subBandeja?: FacturaSubBandeja;
  formato?: string;
  proveedor?: string;
  fechaDesde?: string;
  fechaHasta?: string;
  estado?: FacturaEstado;
  page: number;
  pageSize: number;
}

export interface FacturaListItemDto {
  id: string;
  proveedorId: string;
  proveedorRut: string;
  proveedorNombre: string;
  folio: number;
  tipoDte: number;
  montoTotal: number;
  estado: FacturaEstado | string;
  subBandeja: FacturaSubBandeja | string;
  fechaEmision: string;
  fechaRecepcion: string;
  motivoRechazo?: string | null;
  expedienteId?: string | null;
  contratoReferencia?: string | null;
  tieneValidacion: boolean;
}

export interface FacturaHistorialDto {
  id: string;
  accion: string;
  estadoAnterior?: string | null;
  estadoNuevo: string;
  usuarioId: string;
  ocurridoEn: string;
  detalle?: string | null;
}

export interface FacturaDetalleDto {
  id: string;
  proveedorId: string;
  proveedorRut: string;
  proveedorNombre: string;
  folio: number;
  tipoDte: number;
  montoTotal: number;
  estado: FacturaEstado | string;
  subBandeja: FacturaSubBandeja | string;
  fechaEmision: string;
  fechaRecepcion: string;
  fechaPago?: string | null;
  validacionResultado?: string | null;
  validadoEn?: string | null;
  validadoPor?: string | null;
  aprobadoEn?: string | null;
  aprobadoPor?: string | null;
  rechazadoEn?: string | null;
  rechazadoPor?: string | null;
  motivoRechazo?: string | null;
  expedienteId?: string | null;
  contratoReferencia?: string | null;
  creadoEn: string;
  creadoPor: string;
  actualizadoEn: string;
  historial: FacturaHistorialDto[];
}

export interface PaginatedFacturasResponse {
  items: FacturaListItemDto[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export interface ValidarFacturaRequest {
  resultado: string;
}

export interface RechazarFacturaRequest {
  motivo: string;
}

export interface PagarFacturaRequest {
  fechaPago: string;
}

export interface VincularFacturaRequest {
  expedienteId?: string | null;
  contratoReferencia?: string | null;
}
