import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { despacharDocumento, getAlertasPlazo } from '../lib/api/despachos';

export function useAlertasPlazo() {
  return useQuery({
    queryKey: ['alertas-plazo'],
    queryFn: getAlertasPlazo,
    refetchInterval: 60_000,
  });
}

export function useDespacharDocumento() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ documentoId, observacion }: { documentoId: string; observacion?: string }) =>
      despacharDocumento(documentoId, observacion),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['alertas-plazo'] }),
  });
}
