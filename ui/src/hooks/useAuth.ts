import { useMutation } from '@tanstack/react-query';
import http from '../lib/http';

export function useUpdateProfile() {
  return useMutation({
    mutationFn: (nombre: string) => http.put('/auth/profile', { nombre }),
  });
}

export function useChangePassword() {
  return useMutation({
    mutationFn: (data: { currentPassword: string; newPassword: string }) =>
      http.put('/auth/profile/password', data),
  });
}
