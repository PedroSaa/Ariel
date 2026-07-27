import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  solicitarFirma,
  validarFirma,
  getFirmaTicket,
  getHistorialFirmas,
} from '../lib/api/firmas';
import type {
  HistorialFirmasParams,
  SolicitarFirmaRequest,
} from '../types/firmas';

// ── Query keys ──

export const firmasKeys = {
  historial: (params: HistorialFirmasParams) => ['firmas', 'historial', params] as const,
  ticket: (id: string) => ['firmas', 'ticket', id] as const,
};

// ── Queries ──

export function useFirmasList(params: HistorialFirmasParams = {}) {
  return useQuery({
    queryKey: firmasKeys.historial(params),
    queryFn: () => getHistorialFirmas(params),
  });
}

export function useFirmaTicket(ticketId: string) {
  return useQuery({
    queryKey: firmasKeys.ticket(ticketId),
    queryFn: () => getFirmaTicket(ticketId),
    enabled: Boolean(ticketId),
  });
}

// ── Mutations ──

export function useSolicitarFirma() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: SolicitarFirmaRequest) => solicitarFirma(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['firmas', 'historial'] });
    },
  });
}

export function useValidarFirma() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (ticketId: string) => validarFirma(ticketId),
    onSuccess: (_data, ticketId) => {
      queryClient.invalidateQueries({ queryKey: firmasKeys.ticket(ticketId) });
      queryClient.invalidateQueries({ queryKey: ['firmas', 'historial'] });
    },
  });
}
