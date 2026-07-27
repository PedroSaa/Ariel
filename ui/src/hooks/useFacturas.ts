import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  listFacturas,
  getFactura,
  validarFactura,
  aprobarFactura,
  rechazarFactura,
  pagarFactura,
  vincularFactura,
} from '../lib/api/facturas';
import type {
  FacturaFilters,
  PagarFacturaRequest,
  RechazarFacturaRequest,
  ValidarFacturaRequest,
  VincularFacturaRequest,
} from '../types/factura';

const DEFAULT_FILTERS: FacturaFilters = {
  subBandeja: 'recibidas',
  page: 1,
  pageSize: 20,
};

export function useFacturasList(initial?: Partial<FacturaFilters>) {
  const [filters, setFiltersState] = useState<FacturaFilters>({
    ...DEFAULT_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['facturas', filters],
    queryFn: () => listFacturas(filters),
  });

  const setFilters = useCallback((partial: Partial<FacturaFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: 1 }));
  }, []);

  const resetFilters = useCallback(() => {
    setFiltersState(DEFAULT_FILTERS);
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  const setPageSize = useCallback((pageSize: number) => {
    setFiltersState((prev) => ({ ...prev, pageSize, page: 1 }));
  }, []);

  return {
    ...query,
    filters,
    setFilters,
    resetFilters,
    setPage,
    setPageSize,
  };
}

export function useFactura(id: string | null) {
  return useQuery({
    queryKey: ['facturas', id],
    queryFn: () => getFactura(id!),
    enabled: !!id,
  });
}

function useFacturaMutation<TArgs extends { id: string }>(mutationFn: (args: TArgs) => Promise<unknown>) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn,
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['facturas'] });
      queryClient.invalidateQueries({ queryKey: ['facturas', variables.id] });
    },
  });
}

export function useValidarFactura() {
  return useFacturaMutation(({ id, req }: { id: string; req: ValidarFacturaRequest }) => validarFactura(id, req));
}

export function useAprobarFactura() {
  return useFacturaMutation(({ id }: { id: string }) => aprobarFactura(id));
}

export function useRechazarFactura() {
  return useFacturaMutation(({ id, req }: { id: string; req: RechazarFacturaRequest }) => rechazarFactura(id, req));
}

export function usePagarFactura() {
  return useFacturaMutation(({ id, req }: { id: string; req: PagarFacturaRequest }) => pagarFactura(id, req));
}

export function useVincularFactura() {
  return useFacturaMutation(({ id, req }: { id: string; req: VincularFacturaRequest }) => vincularFactura(id, req));
}
