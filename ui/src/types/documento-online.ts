// ─── Enums ───────────────────────────────────────────────────────────────────

export type EstadoDocumentoOnline = 'Borrador' | 'Guardado' | 'Firmado';

// ─── Config ──────────────────────────────────────────────────────────────────

export interface DocumentoOnlineConfig {
  document: {
    key: string;
    title: string;
    url: string;
    fileType: string;
  };
  editorConfig: {
    callbackUrl: string;
    lang: string;
    mode: 'edit' | 'view';
    user: {
      id: string;
      name: string;
    };
  };
  documentType: string;
  type: 'desktop' | 'mobile';
  token?: string;
}

// ─── State ───────────────────────────────────────────────────────────────────

export interface DocumentoOnlineState {
  documentoOnlineId: string;
  documentoId: string;
  estado: EstadoDocumentoOnline;
  versionActual: number;
  editadoPor: string | null;
  nombreEditor: string | null;
  fechaEdicion: string | null;
  editorUrl: string;
}

// ─── Version ─────────────────────────────────────────────────────────────────

export interface VersionDocumentoOnline {
  id: string;
  versionNumero: number;
  tamanoBytes: number;
  creadoPor: string | null;
  nombreCreador: string | null;
  fechaCreacion: string;
}

// ─── Fields ──────────────────────────────────────────────────────────────────

export interface CampoDinamico {
  nombre: string;
  valor: string;
  tipo: 'text' | 'date' | 'number';
}

// ─── Response / Request ──────────────────────────────────────────────────────

export interface DocumentoOnlineResponse {
  documentoOnlineId: string;
  documentoId: string;
  estado: EstadoDocumentoOnline;
  versionActual: number;
  editorUrl: string;
}

export interface SaveResult {
  error: 0 | 1;
}

export interface RestoreResult {
  success: boolean;
  newVersion: number;
  message: string;
}
