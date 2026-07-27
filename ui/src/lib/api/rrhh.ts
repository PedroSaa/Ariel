import http from '../http';
import type {
  CrearPermisoRequest,
  CrearHorasExtraRequest,
  HorasExtraDetalleDto,
  HorasExtraFilters,
  PaginatedRrhhResponse,
  HorasExtraListItemDto,
  PermisoDetalleDto,
  PermisoFilters,
  PermisoListItemDto,
  PermisoCreado,
  HorasExtraCreada,
  RechazarRequest,
  JornadaResumenDto,
  JornadaDto,
  JornadaFilters,
  CrearJornadaRequest,
  ActualizarJornadaRequest,
  CambiarEstadoJornadaRequest,
  AsignacionJornadaDto,
  PaginatedAsignacionesJornadaResponse,
  AsignacionJornadaFilters,
  CrearAsignacionJornadaRequest,
  FinalizarAsignacionJornadaRequest,
  ResumenJornadaDiaDto,
  PaginatedResumenEquipoResponse,
  ResumenEquipoJornadaParams,
} from '../../types/rrhh';

// ─── Permisos ────────────────────────────────────────────────────────────────

export async function listPermisos(params: PermisoFilters): Promise<PaginatedRrhhResponse<PermisoListItemDto>> {
  const { data } = await http.get<PaginatedRrhhResponse<PermisoListItemDto>>('/rrhh/permisos', {
    params: cleanParams(params),
  });
  return data;
}

export async function getPermiso(id: string): Promise<PermisoDetalleDto> {
  const { data } = await http.get<PermisoDetalleDto>(`/rrhh/permisos/${id}`);
  return data;
}

export async function crearPermiso(req: CrearPermisoRequest): Promise<PermisoCreado> {
  const { data } = await http.post<PermisoCreado>('/rrhh/permisos', req);
  return data;
}

export async function enviarPermiso(id: string): Promise<PermisoDetalleDto> {
  const { data } = await http.post<PermisoDetalleDto>(`/rrhh/permisos/${id}/enviar`);
  return data;
}

export async function aprobarPermiso(id: string): Promise<PermisoDetalleDto> {
  const { data } = await http.post<PermisoDetalleDto>(`/rrhh/permisos/${id}/aprobar`);
  return data;
}

export async function rechazarPermiso(id: string, req: RechazarRequest): Promise<PermisoDetalleDto> {
  const { data } = await http.post<PermisoDetalleDto>(`/rrhh/permisos/${id}/rechazar`, req);
  return data;
}

export async function cancelarPermiso(id: string): Promise<PermisoDetalleDto> {
  const { data } = await http.post<PermisoDetalleDto>(`/rrhh/permisos/${id}/cancelar`);
  return data;
}

// ─── Horas Extras ────────────────────────────────────────────────────────────

export async function listHorasExtras(params: HorasExtraFilters): Promise<PaginatedRrhhResponse<HorasExtraListItemDto>> {
  const { data } = await http.get<PaginatedRrhhResponse<HorasExtraListItemDto>>('/rrhh/horas-extras', {
    params: cleanParams(params),
  });
  return data;
}

export async function getHorasExtra(id: string): Promise<HorasExtraDetalleDto> {
  const { data } = await http.get<HorasExtraDetalleDto>(`/rrhh/horas-extras/${id}`);
  return data;
}

export async function crearHorasExtra(req: CrearHorasExtraRequest): Promise<HorasExtraCreada> {
  const { data } = await http.post<HorasExtraCreada>('/rrhh/horas-extras', req);
  return data;
}

export async function enviarHorasExtra(id: string): Promise<HorasExtraDetalleDto> {
  const { data } = await http.post<HorasExtraDetalleDto>(`/rrhh/horas-extras/${id}/enviar`);
  return data;
}

export async function aprobarHorasExtra(id: string): Promise<HorasExtraDetalleDto> {
  const { data } = await http.post<HorasExtraDetalleDto>(`/rrhh/horas-extras/${id}/aprobar`);
  return data;
}

export async function rechazarHorasExtra(id: string, req: RechazarRequest): Promise<HorasExtraDetalleDto> {
  const { data } = await http.post<HorasExtraDetalleDto>(`/rrhh/horas-extras/${id}/rechazar`, req);
  return data;
}

export async function cancelarHorasExtra(id: string): Promise<HorasExtraDetalleDto> {
  const { data } = await http.post<HorasExtraDetalleDto>(`/rrhh/horas-extras/${id}/cancelar`);
  return data;
}

// ─── Jornadas ────────────────────────────────────────────────────────────────

export async function listJornadas(params: JornadaFilters): Promise<PaginatedRrhhResponse<JornadaResumenDto>> {
  const { data } = await http.get<PaginatedRrhhResponse<JornadaResumenDto>>('/jornadas', {
    params: cleanParams(params as Record<string, unknown>),
  });
  return data;
}

export async function getJornada(id: string): Promise<JornadaDto> {
  const { data } = await http.get<JornadaDto>(`/jornadas/${id}`);
  return data;
}

export async function crearJornada(req: CrearJornadaRequest): Promise<JornadaDto> {
  const { data } = await http.post<JornadaDto>('/jornadas', req);
  return data;
}

export async function actualizarJornada(id: string, req: ActualizarJornadaRequest): Promise<JornadaDto> {
  const { data } = await http.put<JornadaDto>(`/jornadas/${id}`, req);
  return data;
}

export async function cambiarEstadoJornada(id: string, req: CambiarEstadoJornadaRequest): Promise<JornadaDto> {
  const { data } = await http.post<JornadaDto>(`/jornadas/${id}/estado`, req);
  return data;
}

// ─── Asignaciones de Jornada ──────────────────────────────────────────────────

export async function listAsignacionesJornada(
  params: AsignacionJornadaFilters,
): Promise<PaginatedAsignacionesJornadaResponse> {
  const { data } = await http.get<PaginatedAsignacionesJornadaResponse>('/jornadas/asignaciones', {
    params: cleanParams(params as Record<string, unknown>),
  });
  return data;
}

export async function crearAsignacionJornada(
  req: CrearAsignacionJornadaRequest,
): Promise<AsignacionJornadaDto> {
  const { data } = await http.post<AsignacionJornadaDto>('/jornadas/asignaciones', req);
  return data;
}

export async function finalizarAsignacionJornada(
  id: string,
  req: FinalizarAsignacionJornadaRequest,
): Promise<AsignacionJornadaDto> {
  const { data } = await http.post<AsignacionJornadaDto>(`/jornadas/asignaciones/${id}/finalizar`, req);
  return data;
}

export async function eliminarAsignacionJornada(id: string): Promise<void> {
  await http.delete(`/jornadas/asignaciones/${id}`);
}

// ─── Cumplimiento Jornada ─────────────────────────────────────────────────────

export async function getMiResumenJornada(
  fechaDesde: string,
  fechaHasta: string,
): Promise<ResumenJornadaDiaDto[]> {
  const { data } = await http.get<ResumenJornadaDiaDto[]>('/jornadas/cumplimiento/mi-resumen', {
    params: { fechaDesde, fechaHasta },
  });
  return data;
}

export async function getResumenEquipoJornada(
  params: ResumenEquipoJornadaParams,
): Promise<PaginatedResumenEquipoResponse> {
  const { data } = await http.get<PaginatedResumenEquipoResponse>(
    '/jornadas/cumplimiento/equipo',
    {
      params: cleanParams({
        departamentoId: params.departamentoId,
        fecha: params.fecha,
        page: params.page,
        pageSize: params.pageSize,
      }),
    },
  );
  return data;
}

// ─── Helpers ─────────────────────────────────────────────────────────────────

function cleanParams(params: Record<string, unknown>): Record<string, unknown> {
  const clean: Record<string, unknown> = {};
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') {
      clean[key] = value;
    }
  }
  return clean;
}
