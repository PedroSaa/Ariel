import { Link } from 'react-router-dom';
import Spinner from '../../components/atoms/Spinner';
import { useAuth } from '../../contexts/AuthContext';
import { canReviewTeamMarcajes, useResumenEquipoMarcajes } from '../../hooks/useMarcajes';
import { MarcajesForbiddenState } from './MarcajesView';

function formatDateTime(value?: string | null) {
  if (!value) return 'Sin registro';

  return new Date(value).toLocaleString('es-CL', {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  });
}

function formatTipo(tipo?: string | null) {
  return tipo === 'entrada' ? 'Entrada' : tipo === 'salida' ? 'Salida' : 'Sin registro';
}

export default function MarcajesEquipoPage() {
  const { state } = useAuth();
  const isAdmin = canReviewTeamMarcajes(state.user?.rol);
  const departamentoId = state.user?.departamentoId;

  const resumenQuery = useResumenEquipoMarcajes(
    {
      departamentoId: departamentoId ?? '',
      pageNumber: 1,
      pageSize: 20,
    },
    isAdmin && Boolean(departamentoId),
  );

  if (!isAdmin) {
    return <MarcajesForbiddenState />;
  }

  if (!departamentoId) {
    return (
      <div className="mx-auto max-w-4xl rounded-xl border border-amber-200 bg-amber-50 p-6 text-amber-900">
        <h1 className="text-xl font-semibold">Resumen de equipo no disponible</h1>
        <p className="mt-2 text-sm">
          Tu usuario administrador no tiene departamento asociado, así que no podemos cargar el resumen acotado por área.
        </p>
      </div>
    );
  }

  if (resumenQuery.isLoading) {
    return (
      <div className="flex min-h-[16rem] flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <p className="text-sm text-text-base/55">Cargando resumen del equipo...</p>
      </div>
    );
  }

  if (resumenQuery.isError) {
    return (
      <div className="mx-auto max-w-4xl rounded-xl border border-red-200 bg-red-50 p-6 text-red-800">
        <h1 className="text-xl font-semibold">No se pudo cargar el resumen</h1>
        <p className="mt-2 text-sm">
          Verifique el departamento y vuelva a intentarlo. Esta vista sigue restringida solo a administradores.
        </p>
      </div>
    );
  }

  const items = resumenQuery.data?.items ?? [];

  return (
    <div className="mx-auto max-w-5xl space-y-6">
      <section className="rounded-xl border border-border-base bg-surface p-6 shadow-sm">
        <div className="flex flex-col gap-3 md:flex-row md:items-start md:justify-between">
          <div>
            <h1 className="text-2xl font-semibold text-text-base">Resumen de marcajes del equipo</h1>
            <p className="mt-2 text-sm text-text-base/65">
              Vista acotada al departamento del administrador. RRHH y Jefatura siguen fuera de alcance en esta fase.
            </p>
          </div>

          <Link className="text-sm font-medium text-primary-700 hover:text-primary-800" to="/marcajes">
            Volver a marcajes
          </Link>
        </div>
      </section>

      {items.length === 0 ? (
        <section className="rounded-xl border border-dashed border-border-base bg-surface-secondary p-6 text-sm text-text-base/65">
          No hay marcajes del equipo para el departamento actual en la fecha consultada.
        </section>
      ) : (
        <section className="rounded-xl border border-border-base bg-surface shadow-sm">
          <div className="border-b border-border-base px-6 py-4">
            <h2 className="text-lg font-semibold text-text-base">Funcionarios del departamento</h2>
            <p className="mt-1 text-sm text-text-base/55">
              {resumenQuery.data?.totalItems ?? items.length} funcionario{(resumenQuery.data?.totalItems ?? items.length) === 1 ? '' : 's'} con marcajes.
            </p>
          </div>

          <ul className="divide-y divide-border-base">
            {items.map((item) => (
              <li key={`${item.empleadoId}-${item.fechaLocal}`} className="px-6 py-4">
                <div className="flex flex-col gap-3 md:flex-row md:items-center md:justify-between">
                  <div>
                    <p className="text-sm font-semibold text-text-base">Funcionario {item.empleadoId}</p>
                    <p className="mt-1 text-xs text-text-base/55">Fecha local: {item.fechaLocal}</p>
                  </div>

                  <div className="grid gap-2 text-sm text-text-base/70 md:text-right">
                    <p>Total de marcajes: {item.totalMarcajes}</p>
                    <p>Primer marcaje: {formatDateTime(item.primerMarcaje)}</p>
                    <p>Último marcaje: {formatDateTime(item.ultimoMarcaje)}</p>
                    <p>Último tipo: {formatTipo(item.ultimoTipo)}</p>
                  </div>
                </div>
              </li>
            ))}
          </ul>
        </section>
      )}
    </div>
  );
}
