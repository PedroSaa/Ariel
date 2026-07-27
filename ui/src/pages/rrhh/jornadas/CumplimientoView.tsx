import Spinner from '../../../components/atoms/Spinner';
import type {
  EstadoCumplimiento,
  PaginatedResumenEquipoResponse,
  ResumenEquipoJornadaItemDto,
  ResumenJornadaDiaDto,
} from '../../../types/rrhh';

// ─── Formatters ───────────────────────────────────────────────────────────────

export function minutosToHoras(min: number): string {
  const h = Math.floor(min / 60);
  const m = min % 60;
  return `${h}h ${m}m`;
}

// ─── Estado badge ─────────────────────────────────────────────────────────────

const ESTADO_LABELS: Record<EstadoCumplimiento, string> = {
  SinJornada: 'Sin jornada',
  SinMarcas: 'Sin marcas',
  Incompleta: 'Incompleta',
  Completa: 'Completa',
};

function estadoClasses(estado: EstadoCumplimiento): string {
  switch (estado) {
    case 'Completa':
      return 'bg-emerald-50 text-emerald-700 border-emerald-200';
    case 'Incompleta':
      return 'bg-amber-50 text-amber-700 border-amber-200';
    case 'SinMarcas':
      return 'bg-red-50 text-red-700 border-red-200';
    case 'SinJornada':
    default:
      return 'bg-gray-50 text-gray-600 border-gray-200';
  }
}

function EstadoBadge({ estado }: { estado: EstadoCumplimiento }) {
  return (
    <span
      className={[
        'rounded-full border px-2 py-0.5 text-xs font-medium',
        estadoClasses(estado),
      ].join(' ')}
    >
      {ESTADO_LABELS[estado]}
    </span>
  );
}

// ─── Own range section ────────────────────────────────────────────────────────

interface OwnRangeSectionProps {
  resumen: ResumenJornadaDiaDto[] | undefined;
  isLoading: boolean;
  isError: boolean;
  fechaDesde: string;
  fechaHasta: string;
  onFechaDesdeChange: (v: string) => void;
  onFechaHastaChange: (v: string) => void;
}

export function OwnRangeSection({
  resumen,
  isLoading,
  isError,
  fechaDesde,
  fechaHasta,
  onFechaDesdeChange,
  onFechaHastaChange,
}: OwnRangeSectionProps) {
  return (
    <section className="rounded-xl border border-border-base bg-surface shadow-sm">
      <div className="flex flex-col gap-4 border-b border-border-base p-6 md:flex-row md:items-end md:justify-between">
        <div>
          <h2 className="text-lg font-semibold text-text-base">Mi cumplimiento</h2>
          <p className="mt-1 text-sm text-text-base/65">
            Resumen diario de jornada para el rango de fechas seleccionado.
          </p>
        </div>
        <div className="flex flex-wrap gap-3">
          <label className="flex flex-col gap-1 text-xs font-medium text-text-base/70">
            Desde
            <input
              type="date"
              value={fechaDesde}
              onChange={(e) => onFechaDesdeChange(e.target.value)}
              className="rounded-lg border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            />
          </label>
          <label className="flex flex-col gap-1 text-xs font-medium text-text-base/70">
            Hasta
            <input
              type="date"
              value={fechaHasta}
              onChange={(e) => onFechaHastaChange(e.target.value)}
              className="rounded-lg border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            />
          </label>
        </div>
      </div>

      <div className="p-6">
        {isLoading && (
          <div className="flex items-center gap-3">
            <Spinner size="sm" />
            <p className="text-sm text-text-base/55">Cargando resumen...</p>
          </div>
        )}

        {isError && (
          <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
            No se pudo cargar el resumen de jornada. Verificá el rango de fechas e intentá nuevamente.
          </div>
        )}

        {!isLoading && !isError && (!resumen || resumen.length === 0) && (
          <p className="rounded-lg border border-dashed border-border-base bg-surface-secondary px-4 py-6 text-sm text-text-base/65">
            No hay registros para el período seleccionado.
          </p>
        )}

        {!isLoading && !isError && resumen && resumen.length > 0 && (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border-base text-left">
                  <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Fecha</th>
                  <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Día</th>
                  <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Horario</th>
                  <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Esperado</th>
                  <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Trabajado</th>
                  <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Atraso</th>
                  <th className="pb-3 text-xs font-semibold uppercase tracking-wide text-text-base/55">Estado</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-border-base">
                {resumen.map((row) => (
                  <tr key={row.fecha} className="align-middle">
                    <td className="py-3 pr-4 font-medium text-text-base">{row.fecha}</td>
                    <td className="py-3 pr-4 text-text-base/70">{row.diaSemana}</td>
                    <td className="py-3 pr-4 text-text-base/70">
                      {row.tieneJornadaAsignada && row.horaInicioEsperada && row.horaFinEsperada
                        ? `${row.horaInicioEsperada}–${row.horaFinEsperada}`
                        : '—'}
                    </td>
                    <td className="py-3 pr-4 text-text-base/70">
                      {row.tieneJornadaAsignada ? minutosToHoras(row.minutosEsperados) : '—'}
                    </td>
                    <td className="py-3 pr-4 text-text-base/70">
                      {minutosToHoras(row.minutosTrabajados)}
                    </td>
                    <td className="py-3 pr-4">
                      {row.conAtraso ? (
                        <span className="rounded-full border border-amber-200 bg-amber-50 px-2 py-0.5 text-xs font-medium text-amber-700">
                          Atraso {row.atrasoMinutos}m
                        </span>
                      ) : row.salidaAnticipadaMinutos > 0 ? (
                        <span className="rounded-full border border-red-200 bg-red-50 px-2 py-0.5 text-xs font-medium text-red-700">
                          Salida ant. {row.salidaAnticipadaMinutos}m
                        </span>
                      ) : (
                        <span className="text-text-base/40">—</span>
                      )}
                    </td>
                    <td className="py-3">
                      <EstadoBadge estado={row.estado} />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </section>
  );
}

// ─── Equipo section ───────────────────────────────────────────────────────────

interface EquipoSectionProps {
  data: PaginatedResumenEquipoResponse | undefined;
  isLoading: boolean;
  isError: boolean;
  departamentoId: string;
  fecha: string;
  page: number;
  departamentos: { id: string; nombre: string }[];
  onDepartamentoChange: (id: string) => void;
  onFechaChange: (v: string) => void;
  onPageChange: (page: number) => void;
}

function formatMarcaje(value: string | null | undefined): string {
  // Backend sends pre-formatted "HH:mm" strings — return as-is.
  return value ?? '—';
}

export function EquipoSection({
  data,
  isLoading,
  isError,
  departamentoId,
  fecha,
  page,
  departamentos,
  onDepartamentoChange,
  onFechaChange,
  onPageChange,
}: EquipoSectionProps) {
  const items = data?.items ?? [];

  return (
    <section className="rounded-xl border border-border-base bg-surface shadow-sm">
      <div className="flex flex-col gap-4 border-b border-border-base p-6 md:flex-row md:items-end md:justify-between">
        <div>
          <h2 className="text-lg font-semibold text-text-base">Resumen del equipo</h2>
          <p className="mt-1 text-sm text-text-base/65">
            Cumplimiento por funcionario para el departamento y fecha seleccionados.
          </p>
        </div>
        <div className="flex flex-wrap gap-3">
          <label className="flex flex-col gap-1 text-xs font-medium text-text-base/70">
            Departamento
            <select
              value={departamentoId}
              onChange={(e) => onDepartamentoChange(e.target.value)}
              className="rounded-lg border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            >
              <option value="">Seleccionar...</option>
              {departamentos.map((d) => (
                <option key={d.id} value={d.id}>
                  {d.nombre}
                </option>
              ))}
            </select>
          </label>
          <label className="flex flex-col gap-1 text-xs font-medium text-text-base/70">
            Fecha
            <input
              type="date"
              value={fecha}
              onChange={(e) => onFechaChange(e.target.value)}
              className="rounded-lg border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            />
          </label>
        </div>
      </div>

      <div className="p-6">
        {isLoading && (
          <div className="flex items-center gap-3">
            <Spinner size="sm" />
            <p className="text-sm text-text-base/55">Cargando resumen del equipo...</p>
          </div>
        )}

        {isError && (
          <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
            No se pudo cargar el resumen del equipo. Verificá el departamento y la fecha.
          </div>
        )}

        {!isLoading && !isError && items.length === 0 && (
          <p className="rounded-lg border border-dashed border-border-base bg-surface-secondary px-4 py-6 text-sm text-text-base/65">
            No hay datos de cumplimiento para el departamento y fecha seleccionados.
          </p>
        )}

        {!isLoading && !isError && items.length > 0 && (
          <>
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead>
                  <tr className="border-b border-border-base text-left">
                    <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Funcionario</th>
                    <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">1er marcaje</th>
                    <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Último marcaje</th>
                    <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Esperado</th>
                    <th className="pb-3 pr-4 text-xs font-semibold uppercase tracking-wide text-text-base/55">Atraso</th>
                    <th className="pb-3 text-xs font-semibold uppercase tracking-wide text-text-base/55">Estado</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-border-base">
                  {items.map((item: ResumenEquipoJornadaItemDto) => (
                    <tr key={item.empleadoId} className="align-middle">
                      <td className="py-3 pr-4 font-medium text-text-base">{item.nombreEmpleado}</td>
                      <td className="py-3 pr-4 text-text-base/70">{formatMarcaje(item.primerMarcaje)}</td>
                      <td className="py-3 pr-4 text-text-base/70">{formatMarcaje(item.ultimoMarcaje)}</td>
                      <td className="py-3 pr-4 text-text-base/70">{minutosToHoras(item.minutosEsperados)}</td>
                      <td className="py-3 pr-4">
                        {item.atrasoMinutos > 0 ? (
                          <span className="rounded-full border border-amber-200 bg-amber-50 px-2 py-0.5 text-xs font-medium text-amber-700">
                            {item.atrasoMinutos}m
                          </span>
                        ) : (
                          <span className="text-text-base/40">—</span>
                        )}
                      </td>
                      <td className="py-3">
                        <EstadoBadge estado={item.estado} />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            {data && data.totalPaginas > 1 && (
              <div className="mt-4 flex items-center gap-3 text-sm">
                <button
                  disabled={page <= 1}
                  onClick={() => onPageChange(page - 1)}
                  className="rounded-lg border border-border-base px-3 py-1.5 text-text-base/70 hover:bg-surface-secondary disabled:opacity-40"
                >
                  Anterior
                </button>
                <span className="text-text-base/55">
                  Página {data.pagina} de {data.totalPaginas}
                </span>
                <button
                  disabled={page >= data.totalPaginas}
                  onClick={() => onPageChange(page + 1)}
                  className="rounded-lg border border-border-base px-3 py-1.5 text-text-base/70 hover:bg-surface-secondary disabled:opacity-40"
                >
                  Siguiente
                </button>
              </div>
            )}
          </>
        )}
      </div>
    </section>
  );
}
