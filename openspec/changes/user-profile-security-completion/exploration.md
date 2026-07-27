# Exploración: Completar gestión de perfil y seguridad personal

## Resumen Ejecutivo

El perfil de usuario (`/perfil`) y la gestión de seguridad personal tienen **tres brechas concretas y pequeñas** que impiden que los usuarios finales puedan autogestionar su seguridad: (1) la ruta `/perfil` existe pero **no está visible** en la navegación del sidebar, (2) el `UsuarioDto` no expone `MfaEnabled` al frontend, y (3) la `ProfilePage` carece de la sección de MFA (activar/desactivar).

Todo el backend de MFA ya está implementado, testeado y funcional. Las funciones `enableMfa`, `verifyMfa` y `disableMfa` ya existen en el cliente API. El LoginPage ya maneja el desafío MFA correctamente.

El alcance es **genuinamente pequeño**: ~5 archivos frontend + 1 archivo backend. No se requieren nuevos endpoints, ni nueva lógica de negocio, ni cambios arquitectónicos.

---

## Estado Actual

### Frontend — Enrutamiento y navegación
| Aspecto | Estado |
|---------|--------|
| Ruta `/perfil` en router | ✅ Existe (lazy load de `ProfilePage`) |
| Link en sidebar (`AppLayout`) | ❌ **No existe** — `baseNavItems` no incluye `/perfil` |
| Link en header | ❌ Header solo tiene ThemeSwitcher + botón cerrar sesión |

### Frontend — ProfilePage (`ui/src/pages/ProfilePage.tsx`)
| Funcionalidad | Estado |
|---------------|--------|
| Info de usuario (nombre, email, RUT, rol) | ✅ Implementado |
| Editar perfil (nombre, email) | ✅ Implementado con React Hook Form + Zod |
| Cambiar contraseña | ✅ Implementado (cierra sesión post-cambio) |
| Gestión MFA (activar/desactivar) | ❌ **No existe** |
| Estado MFA en `User` type | ❌ `User` interface no tiene `mfaEnabled` |

### Frontend — API client (`lib/api/auth.ts`)
| Función | Estado |
|---------|--------|
| `enableMfa(): EnableMfaResult` | ✅ Implementada, tipada (`POST /auth/mfa/enable`) |
| `verifyMfa(code): MfaVerificationResult` | ✅ Implementada, tipada (`POST /auth/mfa/verify`) |
| `disableMfa(): void` | ✅ Implementada, tipada (`POST /auth/mfa/disable`) |
| `loginMfa(mfaToken, code)` | ✅ Usada en LoginPage |

### Backend — API
| Endpoint | Estado |
|----------|--------|
| `POST /api/auth/mfa/enable` | ✅ Implementado con tests |
| `POST /api/auth/mfa/verify` | ✅ Implementado con tests |
| `POST /api/auth/mfa/disable` | ✅ Implementado con tests |
| `GET /api/auth/me` (UsuarioDto) | ❌ **No incluye `MfaEnabled`** |
| `POST /api/auth/login` (MFA challenge) | ✅ Retorna `requiresMfa` + `mfaToken` |

### Backend — DTOs
- `UsuarioDto` expone: Id, Nombre, Email, Rut, Rol, Departamento, Activo, IntentosRestantes, Permisos
- ❌ `UsuarioDto` **no incluye** `MfaEnabled`
- `EnableMfaResult` retorna `{ provisioningUri, secretKey }`
- `MfaVerificationResult` retorna `{ success, error? }`

### Especificaciones existentes
- `openspec/specs/totp-mfa/spec.md` — Backend MFA completo, OK
- `openspec/specs/user-profile/spec.md` — Perfil de usuario, **no menciona gestión MFA desde el perfil**

---

## Áreas Afectadas

| Archivo | Rol | Cambio Necesario |
|---------|-----|------------------|
| `api/.../Auth/DTOs/UsuarioDto.cs` | Backend DTO | Agregar `bool MfaEnabled` |
| `ui/src/types/auth.ts` | Frontend type | Agregar `mfaEnabled?: boolean` a `User` |
| `ui/src/pages/ProfilePage.tsx` | Página de perfil | Agregar sección MFA (activar/desactivar) |
| `ui/src/components/templates/AppLayout.tsx` | Layout navegación | Agregar link `/perfil` a `baseNavItems` |
| `ui/src/lib/api/auth.ts` | API client | Sin cambios (ya existe) |
| `ui/package.json` | Dependencias | Agregar `qrcode.react` para renderizar QR |
| `ui/src/pages/ProfilePage.test.tsx` | Tests | Agregar tests de la sección MFA |
| `openspec/specs/user-profile/spec.md` | Especificación | Agregar REQ-XX: Gestión MFA desde perfil |

---

## Enfoques

### Enfoque Único Recomendado: Un solo cambio pequeño

Este cambio no justifica split ni enfoques alternativos. Es un **single PR** de menos de 200 líneas.

#### Pros
- Alcance mínimo: solo lo que falta para completar la superficie de usuario
- Backend intacto: no se toca lógica de negocio, solo un field en DTO
- Sin nuevas rutas, sin nuevas páginas
- Sigue el patrón exacto de `ProfilePage` (misma estructura de secciones, mismo manejo de estado)
- Las API functions ya existen y están tipadas

#### Cons
- Hay que agregar dependencia `qrcode.react` (liviana, ~25KB)
- La UX de escaneo QR + verificación requiere un pequeño flujo de 2 pasos en la UI

#### Esfuerzo: **Bajo** (~2-3 horas de implementación)

---

## Desglose Técnico de la Sección MFA

### Flujo "Activar MFA"
1. Usuario hace clic en "Activar MFA" → llama `enableMfa()`
2. Backend genera secreto TOTP, retorna `provisioningUri` + `secretKey`
3. Frontend renderiza QR code (desde `provisioningUri`) + muestra `secretKey` como texto alternativo
4. Usuario escanea QR con su app autenticadora (Google Authenticator, Authy, etc.)
5. Usuario ingresa código de 6 dígitos en un input → llama `verifyMfa(code)`
6. Backend valida el TOTP, activa MFA
7. Frontend actualiza estado: muestra "MFA Activado"

### Flujo "Desactivar MFA"
1. Usuario hace clic en "Desactivar MFA"
2. Mostrar confirmación (ModalDialog o confirmación inline)
3. Usuario confirma → llama `disableMfa()`
4. Backend desactiva MFA
5. Frontend actualiza estado: muestra "MFA Desactivado"

### Estado MFA
- Se determina desde `user.mfaEnabled` (nuevo campo en `UsuarioDto` + `User` type)
- Si `mfaEnabled === true`: mostrar badge verde + botón desactivar
- Si `mfaEnabled === false`: mostrar badge gris + botón activar

---

## En Scope vs Out of Scope

### ✅ En scope (MÍNIMO para completar la experiencia de usuario)
1. Agregar `MfaEnabled` a `UsuarioDto` (backend)
2. Agregar `mfaEnabled` a `User` type (frontend)
3. Agregar sección de gestión MFA en `ProfilePage` (Activación paso a paso + Desactivación con confirmación)
4. Agregar link `/perfil` en `baseNavItems` de `AppLayout`
5. Agregar `qrcode.react` como dependencia
6. Actualizar tests de `ProfilePage` para cubrir la sección MFA
7. Actualizar especificación `user-profile/spec.md` con el nuevo requirement

### ❌ Fuera de scope (explícitamente NO incluir)
- ❌ Cambios en el backend MFA commands/handlers (ya funcionan)
- ❌ Refactor de `AuthContext` para exponer `mfaEnabled` (se toma de `state.user.mfaEnabled`)
- ❌ Nuevos endpoints API
- ❌ Página separada de seguridad (se queda en `/perfil`)
- ❌ Forzar MFA a usuarios (eso es política de admin, no autogestión)
- ❌ Recovery codes para MFA
- ❌ Notificaciones por email al activar/desactivar MFA

---

## Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| `UsuarioDto` se usa en múltiples queries (GetCurrentUser, GetProfile, Login) | Bajo — agregar un `bool` es retrocompatible | Los clientes existentes ignoran campos desconocidos |
| El `User` type se usa en múltiples componentes | Bajo — `mfaEnabled?: boolean` es opcional | Se marca como opcional (`?`) |
| La sección MFA puede hacer que ProfilePage sea muy larga | Bajo — sigue el mismo patrón de secciones que ya existe | Es una sección más, bien delimitada por `<section>` |
| No hay tests actualmente para el API mock de `enableMfa`/`verifyMfa`/`disableMfa` | Medio — hay que agregarlos en `ProfilePage.test.tsx` | Se agregan tests unitarios para cada flujo |
| Dependencia `qrcode.react` puede no estar disponible para React 19 | Medio — verificar compatibilidad | Alternativa: renderizar QR vía `<canvas>` manual con librería `qrcode` (no React) |

---

## Nombre del Cambio Sugerido

**`user-profile-security-completion`**

Claro, autodescriptivo, y captura exactamente qué se completa: la superficie de seguridad del perfil de usuario.

---

## Siguiente Fase Recomendada

**`sdd-spec`** — Escribir el delta spec que agregue el requirement de gestión MFA desde el perfil al spec `user-profile/spec.md`.

El orden recomendado:
1. `sdd-spec` → delta spec con REQ-XX: Gestión MFA desde perfil
2. `sdd-design` → diseño del componente MFA section (sencillo, sigue el patrón existente)
3. `sdd-tasks` → desglose en tareas
4. `sdd-apply` → implementación
5. `sdd-verify` → verificación

Se podría saltar `sdd-design` dado que el diseño es trivial (sigue exactamente el patrón de las secciones existentes en `ProfilePage`), pero se incluye por completitud del pipeline SDD.

---

## Archivos Clave

### Backend
- `api/DocFlow.Application/Auth/DTOs/UsuarioDto.cs`
- `api/DocFlow.Application/Auth/DTOs/EnableMfaResult.cs` (solo referencia, sin cambios)
- `api/DocFlow.Application/Auth/DTOs/MfaVerificationResult.cs` (solo referencia, sin cambios)

### Frontend
- `ui/src/types/auth.ts` — Interface `User`
- `ui/src/pages/ProfilePage.tsx` — La página a modificar
- `ui/src/pages/ProfilePage.test.tsx` — Tests a actualizar
- `ui/src/components/templates/AppLayout.tsx` — Navegación del sidebar
- `ui/src/lib/api/auth.ts` — API functions (ya existen)
- `ui/src/contexts/AuthContext.tsx` — Referencia (sin cambios)

### Especificaciones
- `openspec/specs/user-profile/spec.md` — A actualizar
