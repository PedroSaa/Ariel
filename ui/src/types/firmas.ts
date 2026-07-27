// ── Estado ──

export type EstadoFirma =
  | 'Pendiente'
  | 'EnProceso'
  | 'Firmado'
  | 'Rechazado'
  | 'Expirado';

// ── Models ──

export interface FirmaTicketResumen {
  id: string;
  documentoId: string;
  documentoNumero: string;
  estado: EstadoFirma;
  solicitadoPor: string;
  fechaSolicitud: string;
  fechaValidacion: string | null;
}

export interface FirmaTicketDetalle extends FirmaTicketResumen {
  externalTicketId: string | null;
  solicitadoPorNombre: string;
  observacion: string | null;
  documentoEstado: string;
}

// ── Requests ──

export interface SolicitarFirmaRequest {
  documentoId: string;
}

export interface SolicitarFirmaResponse {
  ticketId: string;
  documentoId: string;
  externalTicketId: string;
  estado: EstadoFirma;
  fechaSolicitud: string;
}

// ── Pagination ──

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  hasNextPage: boolean;
}

// ── Query params ──

export interface HistorialFirmasParams {
  documentoId?: string;
  estado?: EstadoFirma;
  solicitadoPor?: string;
  pageNumber?: number;
  pageSize?: number;
}
