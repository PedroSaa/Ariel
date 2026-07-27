import {
  useAsignacionesJornadaList,
  useCrearAsignacionJornada,
  useFinalizarAsignacionJornada,
  useEliminarAsignacionJornada,
} from '../../../hooks/useAsignacionesJornada';
import { useJornadasList } from '../../../hooks/useJornadas';
import { AsignacionesView } from './AsignacionesView';
import type { CrearAsignacionJornadaRequest } from '../../../types/rrhh';

export default function AsignacionesPage() {
  const { data, isLoading, filters, setPage } = useAsignacionesJornadaList();
  const { data: jornadasData } = useJornadasList({ pageSize: 100, soloActivas: true });

  const crearMutation = useCrearAsignacionJornada();
  const finalizarMutation = useFinalizarAsignacionJornada();
  const eliminarMutation = useEliminarAsignacionJornada();

  function handleCreateSubmit(req: CrearAsignacionJornadaRequest) {
    crearMutation.mutate(req);
  }

  function handleFinalizar(id: string, fechaHasta: string) {
    finalizarMutation.mutate({ id, req: { fechaHasta } });
  }

  function handleEliminar(id: string) {
    eliminarMutation.mutate(id);
  }

  return (
    <AsignacionesView
      data={data}
      isLoading={isLoading}
      page={filters.page ?? 1}
      onPageChange={setPage}
      jornadasData={jornadasData}
      onCreateSubmit={handleCreateSubmit}
      onFinalizar={handleFinalizar}
      onEliminar={handleEliminar}
      isCreating={crearMutation.isPending}
    />
  );
}
