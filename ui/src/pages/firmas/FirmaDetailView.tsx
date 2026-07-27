import { useNavigate } from 'react-router-dom';
import Badge from '../../components/atoms/Badge';
import Button from '../../components/atoms/Button';
import Spinner from '../../components/atoms/Spinner';
import type { EstadoFirma, FirmaTicketDetalle } from '../../types/firmas';

const ESTADO_BADGE_VARIANT: Record<EstadoFirma, 'default' | 'success' | 'warning' | 'danger' | 'info'> = {
  Pendiente: 'warning',
  EnProceso: 'info',
  Firmado: 'success',
  Rechazado: 'danger',
  Expirado: 'default',
};

interface Props {
  ticket: FirmaTicketDetalle | null;
  isLoading: boolean;
  isError: boolean;
  canValidar: boolean;
  isValidando: boolean;
  onValidar: () => void;
}

export default function FirmaDetailView({
  ticket,
  isLoading,
  isError,
  canValidar,
  isValidando,
  onValidar,
}: Props) {
  const navigate = useNavigate();

  if (isLoading) {
    return (
      <div className="flex justify-center py-16">
        <Spinner size="lg" />
      </div>
    );
  }

  if (isError || !ticket) {
    return (
      <div className="p-6 text-center">
        <p className="text-sm text-red-600">
          No se pudo cargar el ticket de firma.
        </p>
        <button
          className="mt-4 text-sm text-primary-700 underline"
          onClick={() => navigate('/firmas')}
        >
          Volver a la lista
        </button>
      </div>
    );
  }

  return (
    <div className="space-y-6 p-6 max-w-2xl mx-auto">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold text-text-base">Detalle de Ticket de Firma</h1>
        <button
          className="text-sm text-primary-700 underline"
          onClick={() => navigate('/firmas')}
        >
          ← Volver
        </button>
      </div>

      {/* Estado */}
      <div className="flex items-center gap-2">
        <span className="text-sm font-medium text-text-base/65">Estado:</span>
        <Badge variant={ESTADO_BADGE_VARIANT[ticket.estado]}>
          {ticket.estado}
        </Badge>
      </div>

      {/* Detalles */}
      <dl className="grid grid-cols-2 gap-x-4 gap-y-3 text-sm">
        <div>
          <dt className="font-medium text-text-base/65">Documento</dt>
          <dd className="text-text-base">{ticket.documentoNumero}</dd>
        </div>
        <div>
          <dt className="font-medium text-text-base/65">Estado documento</dt>
          <dd className="text-text-base">{ticket.documentoEstado}</dd>
        </div>
        <div>
          <dt className="font-medium text-text-base/65">Solicitado por</dt>
          <dd className="text-text-base">{ticket.solicitadoPorNombre}</dd>
        </div>
        <div>
          <dt className="font-medium text-text-base/65">Fecha solicitud</dt>
          <dd className="text-text-base">
            {new Date(ticket.fechaSolicitud).toLocaleString('es-CL')}
          </dd>
        </div>
        {ticket.fechaValidacion && (
          <div>
            <dt className="font-medium text-text-base/65">Fecha validación</dt>
            <dd className="text-text-base">
              {new Date(ticket.fechaValidacion).toLocaleString('es-CL')}
            </dd>
          </div>
        )}
        {ticket.observacion && (
          <div className="col-span-2">
            <dt className="font-medium text-text-base/65">Observación</dt>
            <dd className="text-text-base">{ticket.observacion}</dd>
          </div>
        )}
        {ticket.externalTicketId && (
          <div className="col-span-2">
            <dt className="font-medium text-text-base/65">ID Ticket externo</dt>
            <dd className="font-mono text-text-base/70 text-xs">{ticket.externalTicketId}</dd>
          </div>
        )}
      </dl>

      {/* Actions */}
      {canValidar && (
        <div className="pt-2">
          <Button
            variant="primary"
            onClick={onValidar}
            disabled={isValidando}
          >
            {isValidando ? 'Validando…' : 'Validar Firma'}
          </Button>
        </div>
      )}
    </div>
  );
}
