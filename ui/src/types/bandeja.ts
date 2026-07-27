export type EstadoDocumento =
  | 'Pendiente'
  | 'Recibido'
  | 'EnProceso'
  | 'Firmado'
  | 'Despachado'
  | 'Archivado'
  | 'Anulado'
  | 'Cerrado';

export type TipoFormato =
  | 'REC'
  | 'PAR'
  | 'MEM'
  | 'DES'
  | 'CIR'
  | 'INF'
  | 'OFI'
  | 'RES'
  | 'ORD'
  | 'CAR';

export type SubBandeja = 'principal' | 'docdigital' | 'email' | 'facturas' | 'oc';

export type AccionBandeja =
  | 'recibir'
  | 'derivar'
  | 'reenviar'
  | 'devolver'
  | 'archivar'
  | 'anular'
  | 'destacar';

export type RolUsuario =
  | 'Administrador'
  | 'Usuario'
  | 'Operador'
  | 'MinistroFe'
  | 'Receptor'
  | 'Firmante';

export interface IndicadoresDoc {
  tieneTareas: boolean;
  tieneImagen: boolean;
  tieneAdjuntos: boolean;
  tieneReferencias: boolean;
  tieneObservaciones: boolean;
  tieneFirma: boolean;
}

export interface BandejaItem {
  id: string;
  correlativo: number;
  numero: string;
  fecha: string;
  formato: TipoFormato;
  remitente: string;
  destinatario: string;
  estado: EstadoDocumento;
  prioridad: 'Alta' | 'Media' | 'Baja';
  materia: string;
  destacado: boolean;
  indicadores: IndicadoresDoc;
}

export interface FiltrosBandeja {
  fechaDesde?: string;
  fechaHasta?: string;
  fechaDocumento?: string;
  busqueda?: string;
  formato?: TipoFormato;
  numero?: string;
  correlativo?: number;
  remitente?: string;
  destinatario?: string;
  materia?: string;
  destinoInterno?: string;
  estado?: EstadoDocumento;
  sortColumn?: string;
  sortDirection?: 'asc' | 'desc';
  pagina: number;
  tamanoPagina: number;
}

export interface PaginatedResponse<T> {
  items: T[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export type PaginatedBandeja = PaginatedResponse<BandejaItem>;

// ─── Detalle completo del documento ─────────────────────────────────────────

export interface AdjuntoDetalle {
  id: string;
  nombreArchivo: string;
  url: string;
  tamano: number;
  creadoEn: string;
}

export interface TareaDetalle {
  id: string;
  descripcion: string;
  asignadoAId?: string | null;
  asignadoANombre?: string | null;
  mandanteId?: string;
  mandanteNombre?: string | null;
  observacion?: string | null;
  respuesta?: string | null;
  fechaRespuesta?: string | null;
  fechaCumplimiento?: string | null;
  completada: boolean;
  anulada: boolean;
  creadoEn: string;
  respuestas?: TareaRespuestaDetalle[];
}

export interface TareaRespuestaDetalle {
  id: string;
  usuarioId: string;
  usuarioNombre: string;
  texto: string;
  completa: boolean;
  creadoEn: string;
}

export interface MovimientoDetalle {
  id: string;
  usuarioId: string;
  nombreUsuario: string;
  accion: string;
  observacion: string | null;
  destinatarioId: string | null;
  nombreDestinatario: string | null;
  fechaMovimiento: string;
}

export interface ObservacionDetalle {
  id: string;
  usuarioId: string;
  nombreUsuario: string;
  texto: string;
  creadoEn: string;
}

export interface ReferenciaDetalle {
  id: string;
  documentoReferenciadoId: string;
  creadoEn: string;
}

export interface DocumentoDetalle {
  id: string;
  correlativo: number;
  numero: string;
  fechaDocumento: string;
  formato: TipoFormato;
  remitente: string;
  materia: string;
  prioridad: string;
  estado: EstadoDocumento;
  destacado: boolean;
  esExterno: boolean;
  creadoEn: string;
  actualizadoEn: string;
  nombreCreador: string | null;
  nombreDestinatario: string | null;
  nombreDepartamentoDestino: string | null;
  tipoDocumento?: string | null;
  categoria?: string | null;
  subCategoria?: string | null;
  clasificacion?: string | null;
  departamentoOriginador?: string | null;
  responsable?: string | null;
  fechaIngreso?: string | null;
  fechaRecepcion?: string | null;
  fechaEnvio?: string | null;
  fechaExpiracion?: string | null;
  medioEnvio?: string | null;
  nombreMedioEnvio?: string | null;
  rutMedioEnvio?: string | null;
  tema?: string | null;
  destinosInternos?: string[] | null;
  origenDestinos?: string | null;
  tieneDocumentoOnline?: boolean;
  adjuntos: AdjuntoDetalle[];
  tareas: TareaDetalle[];
  historial: MovimientoDetalle[];
  observaciones: ObservacionDetalle[];
  referencias: ReferenciaDetalle[];
}

export interface CrearTareaDocumentoRequest {
  descripcion: string;
  asignadoAId?: string | null;
  observacion?: string | null;
  fechaRespuesta?: string | null;
  fechaCumplimiento?: string | null;
}

export interface ResponderTareaDocumentoRequest {
  respuesta: string;
  completar?: boolean;
}

export interface CompletarTareaDocumentoRequest {
  fechaCumplimiento?: string | null;
}

export interface DerivarPayload {
  destinatarioId?: string;
  departamentoId?: string;
  observacion?: string;
}

export interface ReenviarPayload {
  destinatarioId: string;
  observacion?: string;
}
