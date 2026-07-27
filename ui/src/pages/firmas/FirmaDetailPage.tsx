import { useParams } from 'react-router-dom';
import { useFirmaTicket, useValidarFirma } from '../../hooks/useFirmas';
import { useAuth } from '../../contexts/AuthContext';
import FirmaDetailView from './FirmaDetailView';

const ROLES_VALIDAR = ['Administrador', 'MinistroFe', 'Firmante'] as const;
const ESTADOS_VALIDABLES = ['Pendiente', 'EnProceso'] as const;

export default function FirmaDetailPage() {
  const { id = '' } = useParams<{ id: string }>();
  const { state: authState } = useAuth();
  const { data: ticket, isLoading, isError } = useFirmaTicket(id);
  const validarMutation = useValidarFirma();

  const userRole = authState.user?.rol ?? '';
  const canValidar =
    ROLES_VALIDAR.includes(userRole as (typeof ROLES_VALIDAR)[number]) &&
    ESTADOS_VALIDABLES.includes(ticket?.estado as (typeof ESTADOS_VALIDABLES)[number]);

  function handleValidar() {
    if (id) validarMutation.mutate(id);
  }

  return (
    <FirmaDetailView
      ticket={ticket ?? null}
      isLoading={isLoading}
      isError={isError}
      canValidar={canValidar}
      isValidando={validarMutation.isPending}
      onValidar={handleValidar}
    />
  );
}
