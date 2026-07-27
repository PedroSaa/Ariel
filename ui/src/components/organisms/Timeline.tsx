import { type ReactNode } from 'react';

export interface TimelineEntry {
  id: string;
  date: string;
  title: string;
  description?: string | null;
  actor?: string | null;
  icon?: ReactNode;
}

interface TimelineProps {
  entries: TimelineEntry[];
  loading?: boolean;
  emptyMessage?: string;
}

function formatFecha(fecha: string): string {
  const d = new Date(fecha);
  if (isNaN(d.getTime())) return fecha;
  return d.toLocaleDateString('es-CL', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

export default function Timeline({
  entries,
  loading = false,
  emptyMessage = 'No hay entradas en la bitácora.',
}: TimelineProps) {
  if (loading) {
    return (
      <div className="animate-pulse space-y-4 p-4">
        {Array.from({ length: 4 }).map((_, i) => (
          <div key={i} className="flex gap-3">
            <div className="w-8 h-8 rounded-full bg-surface-secondary shrink-0" />
            <div className="flex-1 space-y-2">
              <div className="h-4 rounded bg-surface-secondary w-3/4" />
              <div className="h-3 rounded bg-surface-secondary w-1/2" />
            </div>
          </div>
        ))}
      </div>
    );
  }

  if (!entries || entries.length === 0) {
    return (
      <div className="p-8 text-center text-sm text-text-base/45">{emptyMessage}</div>
    );
  }

  return (
    <div className="relative pl-8 space-y-0">
      {/* Vertical line */}
      <div className="absolute left-[15px] top-0 bottom-0 w-0.5 bg-border-base" />

      {entries.map((entry, idx) => (
        <div key={entry.id} className="relative pb-6 last:pb-0">
          {/* Dot */}
          <div
            className={[
              'absolute -left-[23px] top-0.5 w-4 h-4 rounded-full border-2 border-white',
              idx === 0 ? 'bg-primary-600' : 'bg-border-base',
            ].join(' ')}
          />

          <div className="space-y-1">
            <p className="text-xs text-text-base/45">{formatFecha(entry.date)}</p>
            <p className="text-sm font-medium text-text-base">
              {entry.icon && <span className="inline mr-2">{entry.icon}</span>}
              {entry.title}
            </p>
            {entry.actor && (
              <p className="text-xs text-text-base/65">por {entry.actor}</p>
            )}
            {entry.description && (
              <p className="text-sm text-text-base/70 border-l-2 border-border-base pl-3 mt-1">
                {entry.description}
              </p>
            )}
          </div>
        </div>
      ))}
    </div>
  );
}
