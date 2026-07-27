// ─── Email account list item (no secrets) ─────────────────────────────────────

export interface EmailCuentaListItem {
  id: string;
  nombre: string;
  host: string;
  protocolo: string;
  activa: boolean;
  ultimaVerificacion?: string;
}

// ─── Full account DTO (no password exposed) ───────────────────────────────────

export interface EmailCuentaDto {
  id: string;
  nombre: string;
  host: string;
  puerto: number;
  secure: boolean;
  username: string;
  protocolo: string;
  activa: boolean;
  ultimaVerificacion?: string;
}

// ─── Imported message ─────────────────────────────────────────────────────────

export interface EmailMensajeDto {
  id: string;
  cuentaId: string;
  messageId: string;
  from: string;
  subject: string;
  bodyPreview: string;
  receivedAt: string;
  estado: string;
  tieneAdjuntos: boolean;
}

// ─── Inbox item (from IMAP/POP3 bandeja) ──────────────────────────────────────

export interface EmailInboxItemDto {
  messageId: string;
  from: string;
  subject: string;
  bodyPreview: string;
  receivedAt: string;
  hasAttachments: boolean;
}

// ─── Polling log ──────────────────────────────────────────────────────────────

export interface EmailPollingLogDto {
  id: string;
  cuentaId: string;
  cuentaNombre?: string;
  startedAt: string;
  finishedAt?: string;
  receivedCount: number;
  processedCount: number;
  errorCount: number;
  errorMessage?: string;
}

// ─── Paginated envelope ───────────────────────────────────────────────────────

export interface PaginatedEmailResponse<T> {
  items: T[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

// ─── Request DTOs ─────────────────────────────────────────────────────────────

export interface CreateEmailCuentaRequest {
  nombre: string;
  host: string;
  puerto: number;
  secure: boolean;
  username: string;
  password: string;
  protocolo: string;
}

export interface UpdateEmailCuentaRequest {
  nombre: string;
  host: string;
  puerto: number;
  secure: boolean;
  username: string;
  password?: string;
  protocolo: string;
}

export interface ToggleEmailCuentaRequest {
  activar: boolean;
}

// ─── Connection test result ───────────────────────────────────────────────────

export interface EmailConnectionResult {
  success: boolean;
  errorMessage?: string;
}

// ─── Message filters ──────────────────────────────────────────────────────────

export interface EmailFilters {
  cuentaId?: string;
  estado?: string;
  pagina: number;
  tamanoPagina: number;
}

// ─── Polling log filters ──────────────────────────────────────────────────────

export interface EmailPollingLogFilters {
  cuentaId?: string;
  pagina: number;
  tamanoPagina: number;
}
