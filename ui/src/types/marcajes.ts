export const TIPO_MARCAJE = {
  Entrada: 0,
  Salida: 1,
} as const;

export type TipoMarcajeRegistro =
  (typeof TIPO_MARCAJE)[keyof typeof TIPO_MARCAJE];

export type TipoMarcaje = 'entrada' | 'salida';

export interface MarcajeItem {
  id: string;
  empleadoId: string;
  tipo: TipoMarcaje;
  fechaHora: string;
  fechaLocal: string;
  departamentoId: string;
  ubicacion?: string | null;
  registradoPor: string;
}

export interface PaginatedMarcajesResponse {
  items: MarcajeItem[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export interface RegistrarMarcajeRequest {
  tipo: TipoMarcajeRegistro;
  ubicacion?: string;
}

export interface HistorialMarcajesParams {
  pageNumber?: number;
  pageSize?: number;
}

export interface ResumenEquipoMarcajesParams extends HistorialMarcajesParams {
  departamentoId: string;
  fecha?: string;
}

export interface ResumenDepartamentoMarcajeItem {
  empleadoId: string;
  departamentoId: string;
  fechaLocal: string;
  totalMarcajes: number;
  primerMarcaje?: string | null;
  ultimoMarcaje?: string | null;
  ultimoTipo?: TipoMarcaje | null;
}

export interface PaginatedResumenEquipoMarcajesResponse {
  items: ResumenDepartamentoMarcajeItem[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}
