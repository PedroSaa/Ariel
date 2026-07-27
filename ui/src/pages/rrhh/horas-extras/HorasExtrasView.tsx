import type { HorasExtraListItemDto, PaginatedRrhhResponse } from '../../../types/rrhh';

interface HorasExtrasViewProps {
  data: PaginatedRrhhResponse<HorasExtraListItemDto> | undefined;
  isLoading: boolean;
  page: number;
  onPageChange: (page: number) => void;
}

export function HorasExtrasView({ data, isLoading, page, onPageChange }: HorasExtrasViewProps) {
  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12 text-sm text-text-base/55">
        Cargando horas extras...
      </div>
    );
  }

  const items = data?.items ?? [];

  return (
    <section className="space-y-4">
      <div>
        <p className="text-xs font-semibold uppercase tracking-[0.2em] text-primary-700">RRHH</p>
        <h3 className="mt-2 text-xl font-semibold text-text-base">Horas extras</h3>
        <p className="mt-1 text-sm text-text-base/65">
          Registro y aprobación de horas extras del personal.
        </p>
      </div>

      {items.length === 0 ? (
        <div className="rounded-2xl border border-dashed border-border-base bg-surface-secondary p-6 text-center text-sm text-text-base/55">
          No hay registros de horas extras todavía.
        </div>
      ) : (
        <div className="overflow-hidden rounded-xl border border-border-base bg-surface">
          <table className="w-full text-sm">
            <thead className="bg-surface-secondary text-left text-xs font-semibold uppercase tracking-wide text-text-base/55">
              <tr>
                <th className="px-4 py-3">Fecha</th>
                <th className="px-4 py-3">Horario</th>
                <th className="px-4 py-3">Horas</th>
                <th className="px-4 py-3">Motivo</th>
                <th className="px-4 py-3">Estado</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-border-base">
              {items.map((h) => (
                <tr key={h.id} className="hover:bg-surface-secondary">
                  <td className="px-4 py-3 text-text-base">{h.fecha}</td>
                  <td className="px-4 py-3 text-text-base/65">
                    {h.horaInicio} – {h.horaFin}
                  </td>
                  <td className="px-4 py-3 font-medium text-text-base">{h.cantidadHoras}h</td>
                  <td className="px-4 py-3 text-text-base/65">{h.motivo}</td>
                  <td className="px-4 py-3">
                    <EstadoBadge estado={h.estado} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {data && data.totalPaginas > 1 && (
        <div className="flex items-center justify-between text-sm text-text-base/65">
          <span>
            Página {page} de {data.totalPaginas} ({data.totalItems} registros)
          </span>
          <div className="flex gap-2">
            <button
              disabled={page <= 1}
              onClick={() => onPageChange(page - 1)}
              className="rounded-lg border border-border-base px-3 py-1.5 hover:bg-surface-secondary disabled:opacity-40"
            >
              Anterior
            </button>
            <button
              disabled={page >= data.totalPaginas}
              onClick={() => onPageChange(page + 1)}
              className="rounded-lg border border-border-base px-3 py-1.5 hover:bg-surface-secondary disabled:opacity-40"
            >
              Siguiente
            </button>
          </div>
        </div>
      )}
    </section>
  );
}

function EstadoBadge({ estado }: { estado: string }) {
  const colors: Record<string, string> = {
    Borrador: 'bg-surface-secondary text-text-base/65',
    Pendiente: 'bg-yellow-100 text-yellow-700',
    Aprobado: 'bg-green-100 text-green-700',
    Rechazado: 'bg-red-100 text-red-700',
    Cancelado: 'bg-surface-secondary text-text-base/55',
  };
  const color = colors[estado] ?? 'bg-surface-secondary text-text-base/65';
  return (
    <span className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ${color}`}>
      {estado}
    </span>
  );
}
