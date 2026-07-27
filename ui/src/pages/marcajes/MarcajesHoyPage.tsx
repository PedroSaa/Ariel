import { Link } from 'react-router-dom';
import Spinner from '../../components/atoms/Spinner';
import { useMarcajesHoy } from '../../hooks/useMarcajes';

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

export default function MarcajesHoyPage() {
  const { data, isLoading, isError } = useMarcajesHoy();

  if (isLoading) {
    return (
      <div className="flex min-h-[16rem] flex-col items-center justify-center gap-3">
        <Spinner size="lg" />
        <p className="text-sm text-text-base/55">Cargando marcajes de hoy...</p>
      </div>
    );
  }

  if (isError) {
    return (
      <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-4 text-sm text-red-700">
        No se pudieron cargar tus marcajes de hoy.
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <div className="flex items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold text-text-base">Marcajes de hoy</h1>
          <p className="mt-2 text-sm text-text-base/65">Vista enfocada en tus registros del día actual.</p>
        </div>

        <Link className="text-sm font-medium text-primary-700 hover:text-primary-800" to="/marcajes">
          Volver a marcajes
        </Link>
      </div>

      {!data || data.length === 0 ? (
        <div className="rounded-xl border border-dashed border-border-base bg-surface-secondary px-4 py-6 text-sm text-text-base/65">
          No registraste movimientos hoy.
        </div>
      ) : (
        <ul className="space-y-3 rounded-xl border border-border-base bg-surface p-6 shadow-sm">
          {data.map((item) => (
            <li key={item.id} className="rounded-lg border border-border-base px-4 py-3">
              <div className="flex items-center justify-between gap-3">
                <p className="text-sm font-medium text-text-base">
                  {item.tipo === 'entrada' ? 'Entrada' : 'Salida'}
                </p>
                <span className="text-xs uppercase tracking-wide text-text-base/55">{item.tipo}</span>
              </div>
              <p className="mt-1 text-xs text-text-base/55">{formatFechaHora(item.fechaHora)}</p>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
