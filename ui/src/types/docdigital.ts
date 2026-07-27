// ─── Tracking state enum ──────────────────────────────────────────────────────

export type EstadoSeguimiento = 'Pendiente' | 'Entregado' | 'Lectura' | 'Archivado';

// ─── Inbox item (from DocDigital bandeja) ─────────────────────────────────────

export interface DocDigitalBandejaItem {
  docDigitalId: string;
  cite: string;
  remitente: string;
  fechaRecepcion: string;
}

// ─── Registered document DTO ──────────────────────────────────────────────────

export interface DocDigitalDocumentoDto {
  id: string;
  documentoId: string;
  docDigitalId: string;
  cite: string;
  estado: string;
  fechaUltimaActualizacion: string;
}

// ─── Paginated response ───────────────────────────────────────────────────────

export interface PaginatedDocDigitalResponse {
  items: DocDigitalDocumentoDto[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

// ─── Request DTOs ─────────────────────────────────────────────────────────────

export interface RegistrarDocDigitalRequest {
  docDigitalId: string;
  cite: string;
  remitente: string;
  materia: string;
}

export interface EnviarDocDigitalRequest {
  documentoId: string;
}

export interface RefreshTrackingRequest {
  documentoId?: string;
}

export interface RefreshTrackingResult {
  documentosActualizados: number;
}

// ─── Document list filter params ──────────────────────────────────────────────

export interface DocDigitalFilters {
  estado?: string;
  fechaDesde?: string;
  fechaHasta?: string;
  pagina: number;
  tamanoPagina: number;
}
