import { useState, useCallback, useEffect } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { getBandeja, ejecutarAccion } from '../lib/api/bandeja';
import type { FiltrosBandeja, SubBandeja, AccionBandeja, DerivarPayload } from '../types/bandeja';

export function useBandeja(subBandeja: SubBandeja = 'principal', filtros: FiltrosBandeja) {
  const [selectedIds, setSelectedIds] = useState<string[]>([]);

  const filtroKey = JSON.stringify({ subBandeja, ...filtros });

  useEffect(() => {
    setSelectedIds([]);
  }, [filtroKey]);

  const queryClient = useQueryClient();
  const queryKey = [
    'bandeja',
    subBandeja,
    filtros.fechaDesde,
    filtros.fechaHasta,
    filtros.fechaDocumento,
    filtros.busqueda,
    filtros.formato,
    filtros.numero,
    filtros.correlativo,
    filtros.remitente,
    filtros.destinatario,
    filtros.materia,
    filtros.destinoInterno,
    filtros.estado,
    filtros.sortColumn,
    filtros.sortDirection,
    filtros.pagina,
    filtros.tamanoPagina,
  ] as const;

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => getBandeja(subBandeja, filtros),
  });

  const mutation = useMutation({
    mutationFn: ({ accion, ids, payload }: { accion: AccionBandeja; ids: string[]; payload?: DerivarPayload }) =>
      ejecutarAccion(accion, ids, payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bandeja'] });
      setSelectedIds([]);
    },
  });

  const handleSelectRow = useCallback((id: string, checked: boolean) => {
    setSelectedIds((prev) =>
      checked ? [...prev, id] : prev.filter((x) => x !== id),
    );
  }, []);

  const handleSelectAll = useCallback(
    (checked: boolean) => {
      setSelectedIds(checked ? (data?.items.map((d) => d.id) ?? []) : []);
    },
    [data],
  );

  const ejecutar = useCallback(
    (accion: AccionBandeja, ids: string[], payload?: DerivarPayload) => {
      mutation.mutate({ accion, ids, payload });
    },
    [mutation],
  );

  return {
    data,
    isLoading,
    isError,
    error,
    selectedIds,
    isMutating: mutation.isPending,
    handleSelectRow,
    handleSelectAll,
    ejecutar,
  };
}
