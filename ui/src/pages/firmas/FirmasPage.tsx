import { useState } from 'react';
import { useFirmasList, useSolicitarFirma } from '../../hooks/useFirmas';
import { useAuth } from '../../contexts/AuthContext';
import FirmasView from './FirmasView';
import type { EstadoFirma, HistorialFirmasParams } from '../../types/firmas';

const ROLES_SOLICITAR = ['Administrador', 'MinistroFe', 'Firmante'] as const;

export default function FirmasPage() {
  const { state: authState } = useAuth();
  const [params, setParams] = useState<HistorialFirmasParams>({
    pageNumber: 1,
    pageSize: 20,
  });

  const { data, isLoading, isError } = useFirmasList(params);
  const solicitarMutation = useSolicitarFirma();

  const userRole = authState.user?.rol ?? '';
  const canSolicitar = ROLES_SOLICITAR.includes(userRole as (typeof ROLES_SOLICITAR)[number]);

  function handleEstadoChange(estado: EstadoFirma | undefined) {
    setParams((prev) => ({ ...prev, estado, pageNumber: 1 }));
  }

  function handlePageChange(pageNumber: number) {
    setParams((prev) => ({ ...prev, pageNumber }));
  }

  function handleSolicitar(documentoId: string) {
    solicitarMutation.mutate({ documentoId });
  }

  return (
    <FirmasView
      items={data?.items ?? []}
      totalCount={data?.totalCount ?? 0}
      pageNumber={params.pageNumber ?? 1}
      pageSize={params.pageSize ?? 20}
      estadoFiltro={params.estado}
      isLoading={isLoading}
      isError={isError}
      canSolicitar={canSolicitar}
      isSolicitando={solicitarMutation.isPending}
      onEstadoChange={handleEstadoChange}
      onPageChange={handlePageChange}
      onSolicitar={handleSolicitar}
    />
  );
}
