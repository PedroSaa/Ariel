import { Link } from 'react-router-dom';
import Button from '../../components/atoms/Button';
import Spinner from '../../components/atoms/Spinner';
import type { MarcajeItem, PaginatedMarcajesResponse } from '../../types/marcajes';
import type { ResumenJornadaDiaDto } from '../../types/rrhh';

// ─── Mi jornada de hoy panel ──────────────────────────────────────────────────

function minutosToHoras(min: number): string {
  const h = Math.floor(min / 60);
  const m = min % 60;
  return `${h}h ${m}m`;
}

interface MiJornadaHoyPanelProps {
  resumenHoy: ResumenJornadaDiaDto | null;
}

export function MiJornadaHoyPanel({ resumenHoy }: MiJornadaHoyPanelProps) {
  if (!resumenHoy) return null;

  return (
    <article className="rounded-xl border border-border-base bg-surface p-6 shadow-sm">
      <h2 className="text-lg font-semibold text-text-base">Mi jornada de hoy</h2>

      {!resumenHoy.tieneJornadaAsignada ? (
        <p className="mt-3 text-sm text-text-base/65">Sin jornada asignada</p>
      ) : (
        <div className="mt-3 space-y-2 text-sm text-text-base/70">
          {resumenHoy.horaInicioEsperada && resumenHoy.horaFinEsperada && (
            <p>
              <span className="font-medium text-text-base">Horario: </span>
              {resumenHoy.horaInicioEsperada}–{resumenHoy.horaFinEsperada}
            </p>
          )}
          <p>
            <span className="font-medium text-text-base">Trabajado: </span>
            {minutosToHoras(resumenHoy.minutosTrabajados)}
            {' '}/ {minutosToHoras(resumenHoy.minutosEsperados)}
          </p>
          {resumenHoy.conAtraso && (
            <span className="inline-flex rounded-full border border-amber-200 bg-amber-50 px-2 py-0.5 text-xs font-medium text-amber-700">
              Atraso {resumenHoy.atrasoMinutos}m
            </span>
          )}
        </div>
      )}
    </article>
  );
}

// ─── Main view ────────────────────────────────────────────────────────────────

interface MarcajesViewProps {
  history: PaginatedMarcajesResponse | undefined;
  historyErrorMessage: string | null;
  isHistoryLoading: boolean;
  isRegistering: boolean;
  isTodayLoading: boolean;
  lastResult: MarcajeItem | null;
  onRegistrarEntrada: () => void;
  onRegistrarSalida: () => void;
  registerErrorMessage: string | null;
  showTeamEntry: boolean;
  todayItems: MarcajeItem[] | undefined;
  resumenJornadaHoy: ResumenJornadaDiaDto | null;
}

function formatFechaHora(value: string) {
  return new Date(value).toLocaleString('es-CL', {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  });
}

function formatSoloHora(value: string) {
  return new Date(value).toLocaleTimeString('es-CL', {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
  });
}

function tipoLabel(tipo: MarcajeItem['tipo']) {
  return tipo === 'entrada' ? 'Entrada' : 'Salida';
}

function tipoClasses(tipo: MarcajeItem['tipo']) {
  return tipo === 'entrada'
    ? 'bg-emerald-50 text-emerald-700 border-emerald-200'
    : 'bg-amber-50 text-amber-700 border-amber-200';
}

export function MarcajesForbiddenState() {
  return (
    <div className="mx-auto max-w-3xl rounded-xl border border-red-200 bg-red-50 p-6 text-red-800">
      <h2 className="text-lg font-semibold">Acceso restringido</h2>
      <p className="mt-2 text-sm">
        No cuenta con permisos para revisar marcajes de otros funcionarios.
      </p>
    </div>
  );
}

export default function MarcajesView({
  history,
  historyErrorMessage,
  isHistoryLoading,
  isRegistering,
  isTodayLoading,
  lastResult,
  onRegistrarEntrada,
  onRegistrarSalida,
  registerErrorMessage,
  showTeamEntry,
  todayItems,
  resumenJornadaHoy,
}: MarcajesViewProps) {
  const isLoading = isTodayLoading || isHistoryLoading;
  const todayIsEmpty = !todayItems || todayItems.length === 0;
  const historyItems = history?.items ?? [];
  const historyIsEmpty = historyItems.length === 0;

  if (isLoading) {
    return (
      <div className="flex min-h-[16rem] flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <p className="text-sm text-text-base/55">Cargando marcajes...</p>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-5xl space-y-6">
      <section className="rounded-xl border border-border-base bg-surface p-6 shadow-sm">
        <div className="flex flex-col gap-4 md:flex-row md:items-start md:justify-between">
          <div>
            <h1 className="text-2xl font-semibold text-text-base">Marcaje de tiempo</h1>
            <p className="mt-2 text-sm text-text-base/65">
              Registrá tu entrada o salida y revisá solo tu historial personal.
            </p>
          </div>

          <div className="flex flex-wrap gap-3">
            <Button onClick={onRegistrarEntrada} loading={isRegistering}>
              Registrar entrada
            </Button>
            <Button
              variant="secondary"
              onClick={onRegistrarSalida}
              loading={isRegistering}
            >
              Registrar salida
            </Button>
          </div>
        </div>

        {lastResult && (
          <div className="mt-4 rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
            Último registro exitoso: {tipoLabel(lastResult.tipo)} a las{' '}
            {formatSoloHora(lastResult.fechaHora)}.
          </div>
        )}

        {registerErrorMessage && (
          <div className="mt-4 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
            {registerErrorMessage}
          </div>
        )}

        {!showTeamEntry && (
          <div className="mt-4 rounded-lg border border-primary-200 bg-primary-50 px-4 py-3 text-sm text-primary-800">
            La revisión por equipo sigue oculta hasta normalizar soporte de roles RRHH/Jefatura.
          </div>
        )}

        <div className="mt-4 flex flex-wrap gap-4 text-sm">
          <Link className="font-medium text-primary-700 hover:text-primary-800" to="/marcajes/hoy">
            Ver marcajes de hoy
          </Link>
          {showTeamEntry && (
            <Link className="font-medium text-primary-700 hover:text-primary-800" to="/marcajes/equipo">
              Revisar equipo
            </Link>
          )}
        </div>
      </section>

      {resumenJornadaHoy !== null && (
        <MiJornadaHoyPanel resumenHoy={resumenJornadaHoy} />
      )}

      <section className="grid gap-6 lg:grid-cols-2">
        <article className="rounded-xl border border-border-base bg-surface p-6 shadow-sm">
          <div className="flex items-center justify-between gap-3">
            <h2 className="text-lg font-semibold text-text-base">Hoy</h2>
            <span className="text-sm text-text-base/55">
              {todayItems?.length ?? 0} registro{(todayItems?.length ?? 0) === 1 ? '' : 's'}
            </span>
          </div>

          {todayIsEmpty ? (
            <p className="mt-4 rounded-lg border border-dashed border-border-base bg-surface-secondary px-4 py-6 text-sm text-text-base/65">
              Todavía no registraste marcajes hoy.
            </p>
          ) : (
            <ul className="mt-4 space-y-3">
              {todayItems?.map((item) => (
                <li
                  key={item.id}
                  className="flex items-center justify-between rounded-lg border border-border-base px-4 py-3"
                >
                  <div>
                    <p className="text-sm font-medium text-text-base">{tipoLabel(item.tipo)}</p>
                    <p className="text-xs text-text-base/55">{formatFechaHora(item.fechaHora)}</p>
                  </div>
                  <span
                    className={[
                      'rounded-full border px-3 py-1 text-xs font-medium uppercase tracking-wide',
                      tipoClasses(item.tipo),
                    ].join(' ')}
                  >
                    {item.tipo}
                  </span>
                </li>
              ))}
            </ul>
          )}
        </article>

        <article className="rounded-xl border border-border-base bg-surface p-6 shadow-sm">
          <div className="flex items-center justify-between gap-3">
            <h2 className="text-lg font-semibold text-text-base">Historial</h2>
            <span className="text-sm text-text-base/55">Página {history?.pagina ?? 1}</span>
          </div>

          {historyErrorMessage && (
            <div className="mt-4 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
              {historyErrorMessage}
            </div>
          )}

          {!historyErrorMessage && historyIsEmpty ? (
            <p className="mt-4 rounded-lg border border-dashed border-border-base bg-surface-secondary px-4 py-6 text-sm text-text-base/65">
              No hay historial disponible todavía.
            </p>
          ) : (
            <>
              <ul className="mt-4 space-y-3">
                {historyItems.map((item) => (
                  <li key={item.id} className="rounded-lg border border-border-base px-4 py-3">
                    <div className="flex items-center justify-between gap-3">
                      <p className="text-sm font-medium text-text-base">{tipoLabel(item.tipo)}</p>
                      <span className="text-xs text-text-base/55">{item.fechaLocal}</span>
                    </div>
                    <p className="mt-1 text-xs text-text-base/55">{formatFechaHora(item.fechaHora)}</p>
                  </li>
                ))}
              </ul>

              {history && history.totalPaginas > 1 && (
                <div className="mt-4 text-sm text-text-base/55">
                  {history.totalItems} registro{history.totalItems === 1 ? '' : 's'} en total.
                </div>
              )}
            </>
          )}
        </article>
      </section>
    </div>
  );
}
