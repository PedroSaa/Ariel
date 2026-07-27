import type { EstadoDocumento, TipoFormato, IndicadoresDoc } from './bandeja';

export type SortDirection = 'asc' | 'desc';

export interface SortState {
  column: string;
  direction: SortDirection;
}

export interface DocumentoSearchItem {
  id: string;
  correlativo: number;
  numero: string;
  fecha: string;
  formato: TipoFormato;
  remitente: string;
  destinatario: string;
  departamento: string;
  estado: EstadoDocumento;
  prioridad: 'Alta' | 'Media' | 'Baja';
  materia: string;
  indicadores: IndicadoresDoc;
}

export interface DocumentoSearchFilters {
  remitente?: string;
  destinatario?: string;
  estado?: EstadoDocumento;
  departamento?: string;
  fechaDesde?: string;
  fechaHasta?: string;
  formato?: TipoFormato;
  materia?: string;
  busqueda?: string;
  pagina: number;
  tamanoPagina: number;
  sort?: string;
  dir?: string;
}

export interface PaginatedSearchResult {
  items: DocumentoSearchItem[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}
