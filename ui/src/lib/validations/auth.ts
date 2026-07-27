import { z } from 'zod';

export const loginSchema = z.object({
  identifier: z
    .string({ required_error: 'El identificador es requerido' })
    .min(1, 'El identificador es requerido')
    .max(100, 'El identificador no puede superar los 100 caracteres'),
  password: z
    .string({ required_error: 'La contraseña es requerida' })
    .min(1, 'La contraseña es requerida'),
});

export type LoginFormData = z.infer<typeof loginSchema>;

export const updateProfileSchema = z.object({
  nombreCompleto: z
    .string()
    .max(200, 'El nombre no puede superar los 200 caracteres')
    .optional()
    .or(z.literal('')),
  email: z
    .string()
    .email('Formato de email inválido')
    .max(200, 'El email no puede superar los 200 caracteres')
    .optional()
    .or(z.literal('')),
});

export type UpdateProfileFormData = z.infer<typeof updateProfileSchema>;

export const passwordPolicy = z
  .string({ required_error: 'La nueva contraseña es requerida' })
  .min(8, 'La contraseña debe tener al menos 8 caracteres')
  .regex(/[A-Z]/, 'La contraseña debe contener al menos una mayúscula')
  .regex(/[a-z]/, 'La contraseña debe contener al menos una minúscula')
  .regex(/[0-9]/, 'La contraseña debe contener al menos un dígito')
  .regex(/[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]/, 'La contraseña debe contener al menos un carácter especial');

export const changePasswordSchema = z
  .object({
    currentPassword: z
      .string({ required_error: 'La contraseña actual es requerida' })
      .min(1, 'La contraseña actual es requerida'),
    newPassword: passwordPolicy,
    confirmPassword: z
      .string({ required_error: 'Debe confirmar la nueva contraseña' })
      .min(1, 'Debe confirmar la nueva contraseña'),
  })
  .refine((data) => data.newPassword === data.confirmPassword, {
    message: 'Las contraseñas no coinciden',
    path: ['confirmPassword'],
  });

export type ChangePasswordFormData = z.infer<typeof changePasswordSchema>;

export const createUserPasswordPolicy = passwordPolicy;

export const resetPasswordSchema = z.object({
  newPassword: passwordPolicy,
  confirmPassword: z
    .string({ required_error: 'Debe confirmar la nueva contraseña' })
    .min(1, 'Debe confirmar la nueva contraseña'),
}).refine((data) => data.newPassword === data.confirmPassword, {
  message: 'Las contraseñas no coinciden',
  path: ['confirmPassword'],
});

export type ResetPasswordFormData = z.infer<typeof resetPasswordSchema>;
