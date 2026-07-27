# Design: Completar perfil y autogestión MFA

## Technical Approach

Cambio único y superficial (~7 archivos, <200 líneas netas) que conecta la UI de perfil con endpoints MFA ya existentes. No se toca lógica de negocio, infraestructura ni autorización. Se expone `MfaEnabled` en el contrato `UsuarioDto`/`User`, se agrega navegación a `/perfil` y se implementa la sección MFA dentro de `ProfilePage` siguiendo el mismo patrón de secciones existente (estado local, sin TanStack Query, sin contextos adicionales).

## Architecture Decisions

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Estado MFA local vs. TanStack Query | Estado local es más simple y efímero (solo dura en esta página). TQ no justificado porque no hay cache compartida. | Estado local `useState` |
| Sección MFA inline vs. modal aparte | Las otras secciones son inline. La desactivación con contraseña merece un modal corto. | Enable inline, disable con modal confirmatorio |
| `qrcode.react` vs. `qrcode` + canvas | `qrcode.react` es 1 dependencia directa, API declarativa. React 19 compatible según docs. | `qrcode.react` |
| `mfaEnabled` opcional en `User` | El frontend no debe asumir que el campo siempre llega (backends viejos). | `mfaEnabled?: boolean` |

## Data Flow

```
ProfilePage
  │ GET /api/auth/me ──→ return UsuarioDto { ..., mfaEnabled }
  │
  ├── Sección MFA (estado local)
  │   ├── [Activar] ──→ POST /api/auth/mfa/enable ──→ { provisioningUri, secretKey }
  │   │                    → render QR con qrcode.react
  │   │                    → usuario ingresa código de 6 dígitos
  │   │                    → POST /api/auth/mfa/verify { code } ──→ { success, error? }
  │   │                    → si success: mfaEnabled = true, badge "Activado"
  │   │
  │   └── [Desactivar] ──→ Modal con input de contraseña actual
  │                        → POST /api/auth/mfa/disable { currentPassword } ──→ 200
  │                        → mfaEnabled = false, badge "Desactivado"
  │
  └── Badge MFA usa `user.mfaEnabled` del AuthContext (se actualiza vía authLogin)
```

## File Changes

| Archivo | Acción | Descripción |
|---------|--------|-------------|
| `api/DocFlow.Application/Auth/DTOs/UsuarioDto.cs` | Modificar | Agregar `bool MfaEnabled` al record |
| `api/DocFlow.Application/Auth/DTOs/AuthUserMapper.cs` | Modificar | Pasar `usuario.MfaEnabled` en `ToDto` |
| `api/DocFlow.Application/Auth/Commands/Mfa/DisableMfaCommand.cs` | Modificar | Agregar `string CurrentPassword` + validación (ver ⚠️) |
| `ui/src/types/auth.ts` | Modificar | Agregar `mfaEnabled?: boolean` a `User` |
| `ui/src/pages/ProfilePage.tsx` | Modificar | Agregar sección MFA completa (activación 2-pasos, desactivación con modal) |
| `ui/src/pages/ProfilePage.test.tsx` | Modificar | Agregar tests de los 3 flujos MFA |
| `ui/src/components/templates/AppLayout.tsx` | Modificar | Agregar `{ to: '/perfil', label: 'Mi Perfil' }` a `baseNavItems` |
| `openspec/specs/user-profile/spec.md` | Modificar | Fusionar delta REQ-13 en spec principal |

## Interfaces / Contracts

```typescript
// ui/src/types/auth.ts — extensión
export interface User {
  // ... existing fields
  mfaEnabled?: boolean;
}
```

```csharp
// UsuarioDto.cs — extensión
public record UsuarioDto(
    // ... existing properties
    bool MfaEnabled);
```

## Testing Strategy

| Capa | Qué testear | Cómo |
|------|-------------|------|
| Unit (frontend) | Flujo enable: click → QR visible → código inválido → código válido | Mock `enableMfa` y `verifyMfa` en `ProfilePage.test.tsx`, seguir patrón `userEvent` existente |
| Unit (frontend) | Flujo disable: click → modal con contraseña → confirmar → badge cambia | Mock `disableMfa`, verificar que badge pase a "Desactivado" |
| Unit (frontend) | MFA status badge: mfaEnabled=true/false desde AuthContext | Mock `mockUser` con/sin `mfaEnabled` |
| Unit (backend) | `UsuarioDto` incluye `MfaEnabled` | Test existente de mapper o DTO serialization |
| Integración | N/A — no hay nueva lógica de integración |

## Migration / Rollout

No requiere migración. `bool MfaEnabled` es retrocompatible: clientes antiguos ignoran el campo extra.

## ⚠️ Tensiones / Riesgos

1. **Desactivación MFA con contraseña**: El spec REQ-13 exige confirmar con contraseña actual para desactivar, pero `DisableMfaCommand` actual no acepta `currentPassword`. **Propuesta**: agregar `string CurrentPassword` al command y validarlo contra el hash del usuario — es un cambio backend de ~5 líneas, contrario a lo que dice la proposal sobre "backend intacto". Alternativa: desactivar sin contraseña (más débil). **Resolver antes de apply.**
2. **`qrcode.react` compatibilidad React 19**: Verificar publicación reciente; fallback manual con `qrcode` + `<canvas>`.

## Open Questions

- [ ] ¿Se acepta el cambio menor en `DisableMfaCommand` para soportar password confirmation, o se desactiva sin confirmación?
