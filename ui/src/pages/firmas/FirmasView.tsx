import { useNavigate } from 'react-router-dom';
import Badge from '../../components/atoms/Badge';
import Button from '../../components/atoms/Button';
import Spinner from '../../components/atoms/Spinner';
import Pagination from '../../components/molecules/Pagination';
import type { EstadoFirma, FirmaTicketResumen } from '../../types/firmas';

const ESTADO_OPTIONS: Array<{ value: EstadoFirma | ''; label: string }> = [
  { value: '', label: 'Todos los estados' },
  { value: 'Pendiente', label: 'Pendiente' },
  { value: 'EnProceso', label: 'En Proceso' },
  { value: 'Firmado', label: 'Firmado' },
  { value: 'Rechazado', label: 'Rechazado' },
  { value: 'Expirado', label: 'Expirado' },
];

const ESTADO_BADGE_VARIANT: Record<EstadoFirma, 'default' | 'success' | 'warning' | 'danger' | 'info'> = {
  Pendiente: 'warning',
  EnProceso: 'info',
  Firmado: 'success',
  Rechazado: 'danger',
  Expirado: 'default',
};

interface Props {
  items: FirmaTicketResumen[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  estadoFiltro: EstadoFirma | undefined;
  isLoading: boolean;
  isError: boolean;
  canSolicitar: boolean;
  isSolicitando: boolean;
  onEstadoChange: (estado: EstadoFirma | undefined) => void;
  onPageChange: (page: number) => void;
  onSolicitar: (documentoId: string) => void;
}

export default function FirmasView({
  items,
  totalCount,
  pageNumber,
  pageSize,
  estadoFiltro,
  isLoading,
  isError,
  canSolicitar,
  onEstadoChange,
  onPageChange,
}: Props) {
  const navigate = useNavigate();

  return (
    <div className="space-y-4 p-4">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold text-text-base">Firma Electrónica</h1>
      </div>

      {/* Filtro por estado */}
      <div className="flex items-center gap-3">
        <label htmlFor="filtro-estado" className="text-sm font-medium text-text-base/65">
          Estado:
        </label>
        <select
          id="filtro-estado"
          className="rounded border border-border-base bg-surface px-2 py-1 text-sm text-text-base"
          value={estadoFiltro ?? ''}
          onChange={(e) =>
            onEstadoChange(e.target.value ? (e.target.value as EstadoFirma) : undefined)
          }
        >
          {ESTADO_OPTIONS.map((o) => (
            <option key={o.value} value={o.value}>
              {o.label}
            </option>
          ))}
        </select>
      </div>

      {/* Content */}
      {isLoading ? (
        <div className="flex justify-center py-12">
          <Spinner size="lg" />
        </div>
      ) : isError ? (
        <p className="text-center text-sm text-red-600">
          Error al cargar los tickets de firma. Intente nuevamente.
        </p>
      ) : items.length === 0 ? (
        <p className="text-center text-sm text-text-base/55 py-8">
          No se encontraron tickets de firma.
        </p>
      ) : (
        <div className="overflow-x-auto rounded border border-border-base bg-surface">
          <table className="min-w-full text-sm">
            <thead className="bg-surface-secondary">
              <tr>
                <th className="px-4 py-2 text-left font-medium text-text-base/55">Documento</th>
                <th className="px-4 py-2 text-left font-medium text-text-base/55">Estado</th>
                <th className="px-4 py-2 text-left font-medium text-text-base/55">Solicitado por</th>
                <th className="px-4 py-2 text-left font-medium text-text-base/55">Fecha solicitud</th>
                {canSolicitar && (
                  <th className="px-4 py-2 text-left font-medium text-text-base/55">Acciones</th>
                )}
              </tr>
            </thead>
            <tbody className="divide-y divide-border-base">
              {items.map((ticket) => (
                <tr
                  key={ticket.id}
                  className="cursor-pointer hover:bg-surface-secondary"
                  onClick={() => navigate(`/firmas/${ticket.id}`)}
                >
                  <td className="px-4 py-2 text-primary-700">{ticket.documentoNumero}</td>
                  <td className="px-4 py-2">
                    <Badge variant={ESTADO_BADGE_VARIANT[ticket.estado]}>
                      {ticket.estado}
                    </Badge>
                  </td>
                  <td className="px-4 py-2 text-text-base/70">{ticket.solicitadoPor}</td>
                  <td className="px-4 py-2 text-text-base/55">
                    {new Date(ticket.fechaSolicitud).toLocaleDateString('es-CL')}
                  </td>
                  {canSolicitar && <td className="px-4 py-2" />}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Pagination */}
      {totalCount > pageSize && (
        <Pagination
          currentPage={pageNumber}
          totalPages={Math.ceil(totalCount / pageSize)}
          onPageChange={onPageChange}
        />
      )}
    </div>
  );
}
