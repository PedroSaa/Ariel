// ─── Enums ───────────────────────────────────────────────────────────────────
export type EstadoExpediente = 'Pendiente' | 'EnProceso' | 'Cerrado' | 'Archivado';

// ─── List item ───────────────────────────────────────────────────────────────
export interface ExpedienteItem {
  id: string;
  numeroExpediente: string;
  titulo: string;
  descripcion: string | null;
  tipoExpediente: string | null;
  estado: string;
  fechaCreacion: string;
  fechaCierre: string | null;
  departamentoId: string | null;
  departamentoNombre: string | null;
  responsableId: string | null;
  responsableNombre: string | null;
  totalDocumentos: number;
  totalTareas: number;
}

// ─── Detail ──────────────────────────────────────────────────────────────────
export interface DocumentoEnExpediente {
  id: string;
  correlativo: number;
  numero: string;
  fechaDocumento: string;
  formato: string;
  materia: string;
  estado: string;
  remitente: string;
  fechaAgregado: string;
}

export interface Hito {
  id: string;
  titulo: string;
  descripcion: string | null;
  fecha: string;
  tipo: string;
  orden: number;
  completado: boolean;
  parentHitoId: string | null;
}

export interface TareaExpediente {
  id: string;
  descripcion: string;
  asignadoAId: string | null;
  asignadoANombre: string | null;
  fechaVencimiento: string | null;
  completada: boolean;
  fechaCompletado: string | null;
  creadoEn: string;
}

export interface ExpedienteDetalle {
  id: string;
  numeroExpediente: string;
  titulo: string;
  descripcion: string | null;
  tipoExpediente: string | null;
  estado: string;
  fechaCreacion: string;
  fechaCierre: string | null;
  departamentoId: string | null;
  departamentoNombre: string | null;
  responsableId: string | null;
  responsableNombre: string | null;
  creadoEn: string;
  actualizadoEn: string;
  creadoPor: string;
  documentos: DocumentoEnExpediente[];
  hitos: Hito[];
  tareas: TareaExpediente[];
}

// ─── Bitácora ────────────────────────────────────────────────────────────────
export interface BitacoraItem {
  id: string;
  fecha: string;
  usuarioId: string;
  usuarioNombre: string | null;
  accion: string;
  detalle: string | null;
  entidadAfectada: string | null;
}

// ─── Historial (field-level diff) ────────────────────────────────────────────
export interface CambioCampo {
  campo: string;
  valorAnterior: string | null;
  valorNuevo: string | null;
  fecha: string;
  usuarioId: string;
  usuarioNombre: string | null;
}

// ─── Tree view ───────────────────────────────────────────────────────────────
export interface TreeNode {
  id: string;
  tipo: 'Hito' | 'Documento';
  titulo: string;
  orden: number | null;
  completado: boolean | null;
  parentId: string | null;
  hijos: TreeNode[];
}

// ─── Paginated responses ─────────────────────────────────────────────────────
export interface PaginatedResponse<T> {
  items: T[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export type PaginatedExpedientes = PaginatedResponse<ExpedienteItem>;
export type PaginatedBitacora = PaginatedResponse<BitacoraItem>;

// ─── Filters ─────────────────────────────────────────────────────────────────
export interface ExpedienteFilters {
  estado?: string;
  busqueda?: string;
  pagina: number;
  tamanoPagina: number;
}

// ─── Request DTOs ────────────────────────────────────────────────────────────
export interface CrearExpedienteRequest {
  numeroExpediente: string;
  titulo: string;
  descripcion?: string;
  tipoExpediente?: string;
  departamentoId?: string;
  responsableId?: string;
}

export interface ActualizarExpedienteRequest {
  titulo?: string;
  descripcion?: string;
  tipoExpediente?: string;
  departamentoId?: string;
  responsableId?: string;
  accionEstado?: string;
}

export interface ExpedienteDocumentoRequest {
  documentoId: string;
}

export interface CrearHitoRequest {
  titulo: string;
  tipo: number;
  orden: number;
  descripcion?: string;
  fecha?: string;
  parentHitoId?: string;
}

export interface ActualizarHitoRequest {
  titulo?: string;
  descripcion?: string;
  orden?: number;
  completado?: boolean;
  parentHitoId?: string;
}

export interface CrearTareaRequest {
  descripcion: string;
  asignadoAId?: string;
  fechaVencimiento?: string;
}
