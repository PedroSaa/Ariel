// ─── List item ───────────────────────────────────────────────────────────────
export interface ArchiverItem {
  id: string;
  anio: number;
  mes: number;
  caja: string;
  descripcion: string | null;
  estado: string;
  tienePrestamoActivo: boolean;
  creadoEn: string;
}

// ─── Detail ──────────────────────────────────────────────────────────────────
export interface PrestamoItem {
  id: string;
  usuarioId: string;
  usuarioNombre: string | null;
  fechaPrestamo: string;
  fechaDevolucion: string | null;
  observacion: string | null;
  estado: string;
  vencido: boolean;
}

export interface ArchiverDetalle {
  id: string;
  anio: number;
  mes: number;
  caja: string;
  descripcion: string | null;
  estado: string;
  creadoEn: string;
  actualizadoEn: string;
  prestamos: PrestamoItem[];
}

// ─── Paginated response ──────────────────────────────────────────────────────
export interface PaginatedArchivadores {
  items: ArchiverItem[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

// ─── Filters ─────────────────────────────────────────────────────────────────
export interface ArchiverFilters {
  estado?: string;
  busqueda?: string;
  pagina: number;
  tamanoPagina: number;
}

// ─── Request DTOs ────────────────────────────────────────────────────────────
export interface CrearArchivadorRequest {
  anio: number;
  mes: number;
  caja: string;
  descripcion?: string;
}

export interface PrestarRequest {
  observacion?: string;
}
