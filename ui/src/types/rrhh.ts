// ─── Shared ──────────────────────────────────────────────────────────────────

export type EstadoSolicitudRrhh = 'Borrador' | 'Pendiente' | 'Aprobado' | 'Rechazado' | 'Cancelado';

export type TipoPermiso =
  | 'Administrativo'
  | 'Medico'
  | 'Personal'
  | 'Duelo'
  | 'Maternidad'
  | 'Paternidad'
  | 'Otro';

export interface RrhhHistorialDto {
  id: string;
  accion: string;
  estadoAnterior: string | null;
  estadoNuevo: string;
  usuarioId: string;
  ocurridoEn: string;
  detalle: string | null;
}

export interface PaginatedRrhhResponse<T> {
  items: T[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export interface RechazarRequest {
  motivo: string;
}

// ─── Permiso ────────────────────────────────────────────────────────────────

export interface PermisoListItemDto {
  id: string;
  solicitanteId: string;
  tipo: TipoPermiso;
  motivo: string;
  fechaInicio: string;
  fechaFin: string;
  esJornadaCompleta: boolean;
  estado: EstadoSolicitudRrhh;
}

export interface PermisoDetalleDto extends PermisoListItemDto {
  descripcion: string | null;
  horaInicio: string | null;
  horaFin: string | null;
  motivoRechazo: string | null;
  aprobadoPor: string | null;
  aprobadoEn: string | null;
  rechazadoPor: string | null;
  rechazadoEn: string | null;
  creadoPor: string;
  creadoEn: string;
  actualizadoEn: string;
  historial: RrhhHistorialDto[];
}

export interface PermisoCreado {
  id: string;
  estado: string;
}

export interface PermisoFilters {
  solicitanteId?: string;
  estado?: EstadoSolicitudRrhh;
  fechaDesde?: string;
  fechaHasta?: string;
  page?: number;
  pageSize?: number;
}

export interface CrearPermisoRequest {
  solicitanteId: string;
  tipo: TipoPermiso;
  motivo: string;
  fechaInicio: string;
  fechaFin: string;
  esJornadaCompleta?: boolean;
  horaInicio?: string | null;
  horaFin?: string | null;
  descripcion?: string | null;
}

// ─── HorasExtra ─────────────────────────────────────────────────────────────

export interface HorasExtraListItemDto {
  id: string;
  funcionarioId: string;
  fecha: string;
  horaInicio: string;
  horaFin: string;
  cantidadHoras: number;
  motivo: string;
  estado: EstadoSolicitudRrhh;
}

export interface HorasExtraDetalleDto extends HorasExtraListItemDto {
  descripcion: string | null;
  motivoRechazo: string | null;
  aprobadoPor: string | null;
  aprobadoEn: string | null;
  rechazadoPor: string | null;
  rechazadoEn: string | null;
  creadoPor: string;
  creadoEn: string;
  actualizadoEn: string;
  historial: RrhhHistorialDto[];
}

export interface HorasExtraCreada {
  id: string;
  estado: string;
}

export interface HorasExtraFilters {
  funcionarioId?: string;
  estado?: EstadoSolicitudRrhh;
  fechaDesde?: string;
  fechaHasta?: string;
  page?: number;
  pageSize?: number;
}

export interface CrearHorasExtraRequest {
  funcionarioId: string;
  fecha: string;
  horaInicio: string;
  horaFin: string;
  motivo: string;
  descripcion?: string | null;
}

// ─── Jornadas ────────────────────────────────────────────────────────────────

export type DiaSemana = 'Lunes' | 'Martes' | 'Miercoles' | 'Jueves' | 'Viernes' | 'Sabado' | 'Domingo';

export const DIA_SEMANA_LABELS: Record<DiaSemana, string> = {
  Lunes: 'Lunes',
  Martes: 'Martes',
  Miercoles: 'Miércoles',
  Jueves: 'Jueves',
  Viernes: 'Viernes',
  Sabado: 'Sábado',
  Domingo: 'Domingo',
};

export const DIAS_SEMANA_ORDERED: DiaSemana[] = [
  'Lunes',
  'Martes',
  'Miercoles',
  'Jueves',
  'Viernes',
  'Sabado',
  'Domingo',
];

export interface JornadaResumenDto {
  id: string;
  nombre: string;
  activa: boolean;
  toleranciaAtrasoMinutos: number;
  horasSemanalesTeoricas: number;
  cantidadBloques: number;
}

export interface JornadaBloqueDto {
  diaSemana: DiaSemana;
  horaInicio: string;
  horaFin: string;
  minutosColacion: number;
  minutosLaborales: number;
}

export interface JornadaDto {
  id: string;
  nombre: string;
  descripcion?: string | null;
  activa: boolean;
  toleranciaAtrasoMinutos: number;
  horasSemanalesTeoricas: number;
  creadoPor: string;
  creadoEn: string;
  actualizadoEn: string;
  bloques: JornadaBloqueDto[];
}

export interface JornadaFilters {
  nombre?: string;
  soloActivas?: boolean;
  page?: number;
  pageSize?: number;
}

export interface CrearJornadaRequest {
  nombre: string;
  descripcion?: string | null;
  toleranciaAtrasoMinutos: number;
}

export interface ActualizarJornadaBloqueRequest {
  diaSemana: DiaSemana;
  horaInicio: string;
  horaFin: string;
  minutosColacion: number;
}

export interface ActualizarJornadaRequest {
  nombre: string;
  descripcion?: string | null;
  toleranciaAtrasoMinutos: number;
  bloques: ActualizarJornadaBloqueRequest[];
}

export interface CambiarEstadoJornadaRequest {
  activa: boolean;
}

// ─── AsignacionJornada ────────────────────────────────────────────────────────

export type NivelAsignacion = 'Trabajador' | 'Departamento';

export interface AsignacionJornadaDto {
  id: string;
  jornadaId: string;
  jornadaNombre: string;
  nivel: NivelAsignacion;
  destinoId: string;
  fechaDesde: string;
  fechaHasta: string | null;
  creadoPor: string;
  creadoEn: string;
  actualizadoEn: string;
}

export interface PaginatedAsignacionesJornadaResponse {
  items: AsignacionJornadaDto[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export interface AsignacionJornadaFilters {
  nivel?: NivelAsignacion;
  destinoId?: string;
  jornadaId?: string;
  soloVigentes?: boolean;
  page?: number;
  pageSize?: number;
}

export interface CrearAsignacionJornadaRequest {
  jornadaId: string;
  nivel: NivelAsignacion;
  destinoId: string;
  fechaDesde: string;
  fechaHasta?: string | null;
}

export interface FinalizarAsignacionJornadaRequest {
  fechaHasta: string;
}

// ─── Cumplimiento Jornada ─────────────────────────────────────────────────────

export type EstadoCumplimiento = 'SinJornada' | 'SinMarcas' | 'Incompleta' | 'Completa';

export interface ResumenJornadaDiaDto {
  fecha: string;
  empleadoId: string;
  tieneJornadaAsignada: boolean;
  diaSemana: string;
  horaInicioEsperada: string | null;
  horaFinEsperada: string | null;
  minutosEsperados: number;
  minutosTrabajados: number;
  atrasoMinutos: number;
  salidaAnticipadaMinutos: number;
  estado: EstadoCumplimiento;
  conAtraso: boolean;
}

export interface ResumenEquipoJornadaItemDto {
  empleadoId: string;
  nombreEmpleado: string;
  departamentoId: string;
  fecha: string;
  tieneJornadaAsignada: boolean;
  primerMarcaje: string | null;
  ultimoMarcaje: string | null;
  minutosEsperados: number;
  atrasoMinutos: number;
  estado: EstadoCumplimiento;
}

export interface PaginatedResumenEquipoResponse {
  items: ResumenEquipoJornadaItemDto[];
  totalItems: number;
  pagina: number;
  totalPaginas: number;
}

export interface ResumenEquipoJornadaParams {
  departamentoId: string;
  fecha: string;
  page?: number;
  pageSize?: number;
}
