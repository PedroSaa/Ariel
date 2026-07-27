import { useState } from 'react';
import {
  useJornadasList,
  useJornada,
  useCrearJornada,
  useActualizarJornada,
  useCambiarEstadoJornada,
} from '../../../hooks/useJornadas';
import { JornadasView } from './JornadasView';
import type { ActualizarJornadaBloqueRequest } from '../../../types/rrhh';

export default function JornadasPage() {
  const [selectedId, setSelectedId] = useState<string | null>(null);

  const { data, isLoading, filters, setPage } = useJornadasList();
  const { data: jornadaDetalle, isLoading: isLoadingJornada } = useJornada(selectedId);

  const crearMutation = useCrearJornada();
  const actualizarMutation = useActualizarJornada();
  const cambiarEstadoMutation = useCambiarEstadoJornada();

  function handleEditClick(id: string) {
    setSelectedId(id);
  }

  function handleToggleEstado(id: string, activa: boolean) {
    cambiarEstadoMutation.mutate({ id, activa });
  }

  function handleCreateSubmit(nombre: string, descripcion: string, toleranciaAtrasoMinutos: number) {
    crearMutation.mutate({ nombre, descripcion: descripcion || null, toleranciaAtrasoMinutos });
  }

  function handleUpdateSubmit(
    id: string,
    nombre: string,
    descripcion: string,
    toleranciaAtrasoMinutos: number,
    bloques: ActualizarJornadaBloqueRequest[],
  ) {
    actualizarMutation.mutate({
      id,
      req: { nombre, descripcion: descripcion || null, toleranciaAtrasoMinutos, bloques },
    });
  }

  return (
    <JornadasView
      data={data}
      isLoading={isLoading}
      page={filters.page ?? 1}
      onPageChange={setPage}
      selectedJornada={jornadaDetalle}
      isLoadingJornada={isLoadingJornada}
      onEditClick={handleEditClick}
      onToggleEstado={handleToggleEstado}
      onCreateSubmit={handleCreateSubmit}
      onUpdateSubmit={handleUpdateSubmit}
      isCreating={crearMutation.isPending}
      isUpdating={actualizarMutation.isPending}
    />
  );
}
