# Propuesta: Completar gestión de perfil y seguridad personal

## Intención

Tres brechas concretas impiden que los usuarios finales autogestionen su seguridad desde el perfil: (1) `/perfil` existe como ruta pero no es descubrible desde la navegación, (2) el frontend desconoce el estado MFA del usuario porque `UsuarioDto` no expone `MfaEnabled`, y (3) `ProfilePage` no tiene sección de gestión MFA (activar/verificar/desactivar). El backend MFA ya está completo y testeado; solo falta la superficie de usuario.

## Alcance

### In Scope
- Agregar `MfaEnabled` a `UsuarioDto` (backend, 1 property)
- Agregar `mfaEnabled` a `User` type (frontend, opcional)
- Agregar link `/perfil` en `baseNavItems` del `AppLayout`
- Implementar sección MFA en `ProfilePage` (activación 2-pasos con QR, desactivación con confirmación)
- Agregar dependencia `qrcode.react`
- Actualizar `ProfilePage.test.tsx`
- Actualizar `openspec/specs/user-profile/spec.md` con REQ para autogestión MFA

### Fuera de Scope
- Cambios en backend MFA commands/handlers (ya funcionan)
- Refactor de AuthContext (mfaEnabled se lee de `state.user`)
- Nueva página de seguridad separada
- Forzar MFA a usuarios (política admin, no autogestión)
- Recovery codes o notificaciones por email

## Capacidades

### Capacidades Nuevas
<!-- Ninguna — la autogestión MFA es una ampliación de user-profile -->

### Capacidades Modificadas
- `user-profile`: Agregar requirement REQ-XX: autogestión MFA desde el perfil (activación paso a paso, desactivación con confirmación, visualización de estado)

## Enfoque

Cambio único y pequeño (~6 archivos, <200 líneas). Sigue el patrón exacto de secciones existente en `ProfilePage`: mismo manejo de estado local, mismos componentes atómicos, mismo layout de secciones. Backend intacto salvo 1 property en DTO.

## Áreas Afectadas

| Archivo | Impacto | Descripción |
|---------|---------|-------------|
| `api/.../Auth/DTOs/UsuarioDto.cs` | Modificado | Agregar `bool MfaEnabled` |
| `api/.../Auth/DTOs/AuthUserMapper.cs` | Modificado | Mapear `usuario.MfaEnabled` |
| `ui/src/types/auth.ts` | Modificado | Agregar `mfaEnabled?: boolean` a `User` |
| `ui/src/pages/ProfilePage.tsx` | Modificado | Agregar sección MFA completa |
| `ui/src/pages/ProfilePage.test.tsx` | Modificado | Tests de flujos MFA |
| `ui/src/components/templates/AppLayout.tsx` | Modificado | Agregar `/perfil` a `baseNavItems` |
| `openspec/specs/user-profile/spec.md` | Modificado | Agregar REQ autogestión MFA |

## Riesgos

| Riesgo | Probabilidad | Mitigación |
|--------|--------------|------------|
| `UsuarioDto` usado en múltiples queries | Baja — `bool` es retrocompatible | Clientes ignoran campos extra |
| `qrcode.react` incompatible con React 19 | Media | Verificar; fallback: `qrcode` + `<canvas>` manual |
| ProfilePage se alarga | Baja — sigue mismo patrón de secciones | Cada sección es un `<section>` autocontenido |

## Plan de Rollback

Revert commit único. Si hay problemas en producción, el peor caso es que `/perfil` no esté visible en el sidebar (sin impacto funcional). La sección MFA no afecta otras rutas ni el flujo de login.

## Dependencias

- `qrcode.react` (o `qrcode` + canvas como fallback)

## Criterios de Éxito

- [ ] Usuario puede navegar a `/perfil` desde el sidebar
- [ ] Usuario ve su estado MFA (activado/desactivado) en la página de perfil
- [ ] Usuario puede activar MFA escaneando QR y verificando código
- [ ] Usuario puede desactivar MFA con confirmación
- [ ] Tests unitarios cubren los 3 flujos MFA (activar, verificar, desactivar)
- [ ] Todos los tests existentes siguen pasando
