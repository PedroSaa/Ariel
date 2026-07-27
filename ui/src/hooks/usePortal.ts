import { useMutation, useQuery } from '@tanstack/react-query';
import { crearPortalOirs, getPortalAcceso, getPortalHome, getPortalOirsSeguimiento, getPortalTramite, listPortalTramites } from '../lib/api/portal';

export function usePortalHome() {
  return useQuery({
    queryKey: ['portal', 'home'],
    queryFn: getPortalHome,
  });
}

export function usePortalTramites(params: { q?: string; page?: number; pageSize?: number } = {}) {
  return useQuery({
    queryKey: ['portal', 'tramites', params],
    queryFn: () => listPortalTramites(params),
  });
}

export function usePortalTramite(id?: string | null) {
  return useQuery({
    queryKey: ['portal', 'tramite', id],
    queryFn: () => getPortalTramite(id as string),
    enabled: Boolean(id),
  });
}

export function usePortalAcceso() {
  return useQuery({
    queryKey: ['portal', 'acceso'],
    queryFn: getPortalAcceso,
  });
}

export function useCrearPortalOirs() {
  return useMutation({
    mutationFn: crearPortalOirs,
  });
}

export function usePortalOirsSeguimiento(codigo?: string | null) {
  return useQuery({
    queryKey: ['portal', 'oirs-seguimiento', codigo],
    queryFn: () => getPortalOirsSeguimiento(codigo as string),
    enabled: Boolean(codigo),
    retry: false,
  });
}
