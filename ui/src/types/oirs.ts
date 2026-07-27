export type EstadoOirs = 'Recibido' | 'EnGestion' | 'Derivado' | 'Respondido' | 'Cerrado';

export interface OirsListFilters {
  q?: string;
  estado?: EstadoOirs;
  fechaDesde?: string;
  fechaHasta?: string;
  page: number;
  pageSize: number;
}

export interface OirsOficinaFilters {
  q?: string;
  unidadDestinoId?: string;
  estado?: EstadoOirs;
  page: number;
  pageSize: number;
}

export interface OirsListItemDto {
  id: string;
  codigoSeguimiento: string;
  solicitanteNombre: string;
  materia: string;
  unidadDestino?: string | null;
  estado: EstadoOirs | string;
  creadoEn: string;
}

export interface PaginatedOirsResponse {
  items: OirsListItemDto[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface OirsRespuestaDto {
  id: string;
  textoRespuesta: string;
  referenciaDocumento?: string | null;
  usuarioId: string;
  registradaEn: string;
}

export interface OirsTrazabilidadItemDto {
  id: string;
  accion: string;
  estadoAnterior?: string | null;
  estadoNuevo: string;
  usuarioId: string;
  ocurridoEn: string;
  detalle?: string | null;
}

export interface OirsDetalleDto {
  id: string;
  codigoSeguimiento: string;
  estado: EstadoOirs | string;
  solicitanteNombre: string;
  materia: string;
  descripcion?: string | null;
  unidadDestino?: string | null;
  observacionDerivacion?: string | null;
  respuestaOficial?: string | null;
  referenciaDocumentoRespuesta?: string | null;
  creadoPor: string;
  creadoEn: string;
  actualizadoEn: string;
  derivadoPor?: string | null;
  derivadoEn?: string | null;
  respondidoPor?: string | null;
  respondidoEn?: string | null;
  cerradoPor?: string | null;
  cerradoEn?: string | null;
  respuestas: OirsRespuestaDto[];
  historial: OirsTrazabilidadItemDto[];
}

export interface OirsCreadaDto {
  id: string;
  codigoSeguimiento: string;
  estado: EstadoOirs | string;
  solicitanteNombre: string;
  materia: string;
  descripcion?: string | null;
  creadoEn: string;
}

export interface CrearOirsRequest {
  nombreSolicitante: string;
  email?: string | null;
  telefono?: string | null;
  materia: string;
  descripcion?: string | null;
}

export interface DerivarOirsRequest {
  unidadDestino?: string | null;
  observacion?: string | null;
}

export interface ResponderOirsRequest {
  respuestaOficial: string;
  referenciaDocumento?: string | null;
}
