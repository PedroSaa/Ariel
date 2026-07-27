# Exploración: admin-backups-phase3 — Restore + Encripción + Cloud Storage

## Resumen Ejecutivo

El módulo `admin-respaldos` tiene motor asíncrono real (Phase 1), scheduler automático con configuración persistente desde UI (Phase 2), y retención configurable. Todo lo que se construyó hasta ahora cubre **generación y almacenamiento** de respaldos. Lo que NO existe:

- **Restauración**: no hay forma de recuperar la BD desde un respaldo
- **Cifrado**: los archivos `.sql.gz` se almacenan en texto plano en el filesystem
- **Cloud**: los archivos viven solo en disco local, sin replicación externa
- **Notificaciones**: el admin no sabe si un respaldo falló a menos que abra la UI

La restauración **es el feature faltante más crítico** para considerar el módulo "production-grade". Un backup que no se puede restaurar no es un backup — es un archive. El cifrado y cloud storage son mejoras importantes pero operacionales, no bloqueantes de producción.

**Recomendación principal**: Separar en dos cambios. El **próximo cambio** debe ser solo **restauración + notificaciones básicas** (`admin-backups-restore`). Dejar cifrado + cloud storage para un cambio posterior (`admin-backups-storage-security`).

---

## Estado Actual (post-Phase 1 + Phase 2)

### Backend

| Componente | Archivo | Estado |
|------------|---------|--------|
| Worker async | `RespaldoBackgroundService.cs` | ✅ Channel single-reader, consume uno a la vez |
| Motor dump | `BackupEngine.cs` | ✅ Shell-out pg_dump/sqlcmd con timeout |
| Scheduler | `RespaldoSchedulerService.cs` | ✅ PeriodicTimer 60s, configurable desde UI |
| Retención | `RetentionService.cs` | ✅ Lee MaxBackupCount + RetentionDays desde RespaldoConfig |
| Entidad config | `RespaldoConfig.cs` | ✅ Persistente en BD, editable vía API |
| Endpoints CRUD config | `AdminRespaldosController.cs` | ✅ GET/PUT /api/admin/respaldos/config |
| Restore flow | — | ❌ No existe |
| Cifrado | — | ❌ No existe |
| Cloud storage | — | ❌ No existe |
| Notificaciones falla | — | ❌ No existe |
| Health check respaldos | — | ❌ No existe |

### Frontend

| Componente | Archivo | Estado |
|------------|---------|--------|
| Página respaldos | `AdminRespaldosPage.tsx` | ✅ Tabs (Respaldos + Configuración), tabla, descarga, trigger |
| Config form | `RespaldoConfigForm.tsx` | ✅ Formulario completo con validación cliente |
| Restore UI | — | ❌ No existe |
| Notificaciones | — | ❌ No existe |

### Seguridad Existente

| Aspecto | Estado |
|---------|--------|
| Endpoints protegidos con `[Authorize(Roles="Administrador")]` + `[RequireMfa]` | ✅ |
| Descarga via `PhysicalFileResult` (sin buffer en RAM) | ✅ |
| Validación de estado antes de descarga (solo Completado) | ✅ |
| **Path traversal en download** — no se valida que `respaldo.Ruta` esté dentro de `OutputPath` | ⚠️ **Vulnerabilidad** |
| Archivos en disco en texto plano (`.sql.gz` sin cifrar) | ❌ |
| Sin autenticación adicional para operaciones destructivas (restore) | ❌ |

---

## Análisis de Features

### 1. Restore Flow

**Qué implica**: Poder seleccionar un respaldo completado desde la UI y ejecutar la restauración de la base de datos.

**Componentes necesarios**:
- Nueva entidad `RestoreLog` (o reusar `Respaldo` con un tipo/tabla separada) para trackear operaciones de restore
- Nuevo endpoint: `POST /api/admin/respaldos/{id}/restore`
- Nuevo `RestoreBackgroundService` o reusar el existente con un Channel separado
- `RestoreEngine`: shell-out a `pg_restore` / `sqlcmd -i` con timeout
- Confirmación en UI: "Esto sobrescribirá la base de datos actual. Escriba el nombre del respaldo para confirmar."
- Tracking visual en UI: progreso del restore, estado, log de resultados

**Riesgos**:
- ⚠️ **Operación destructiva**: un restore mal ejecutado pierde datos
- ⚠️ **BD en uso**: pg_restore requiere que la BD exista pero vacía; no se puede restore sobre una BD en producción activa
- ⚠️ **Versiones de pg_dump/pg_restore**: deben coincidir con la versión del servidor PostgreSQL

**Enfoques**:

| Enfoque | Pros | Contras | Esfuerzo |
|---------|------|---------|----------|
| **A: Mismo Channel, mismo BackgroundService** | Reusa infraestructura existente, serializado automáticamente | Mezcla concerns (backup vs restore), el restore bloquea backups entrantes, dificulta priorización | Bajo |
| **B: Channel separado + RestoreBackgroundService** | Concerns separados, restore no bloquea backups, más fácil de monitorear | Más boilerplate (nuevo HostedService), double-write en BD | **Medio ✅** |
| **C: Comando síncrono (HTTP timeout largo)** | Simple, resultado inmediato | Timeout HTTP para BD grandes (~minutos), pésima UX si falla a mitad | Alto riesgo |

**Recomendación: Enfoque B** — Channel separado para restore, con su propio BackgroundService. Esto permite que los backups sigan ejecutándose incluso si un restore está corriendo (aunque en la práctica no deberían solaparse).

### 2. Encryption at Rest

**Qué implica**: El archivo `.sql.gz` se cifra con AES-256-GCM antes de escribirse a disco, y se descifra antes de descargar o restaurar.

**Componentes necesarios**:
- Servicio `IBackupEncryptor` con métodos `Encrypt(Stream) → Stream` y `Decrypt(Stream) → Stream`
- Clave de cifrado gestionada de forma segura (no hardcoded)
- El output file debe seguir siendo `.sql.gz` pero cifrado (ej. `.sql.gz.enc` o mantener extensión + header mágico)
- Integración con: BackupEngine (cifrar post-dump), Download (descifrar al servir), Restore (descifrar pre-restore)
- Decidir si cifrar EN MEMORIA (streaming) o post-dump (archivo temporal → cifrar → borrar original)

**Riesgos**:
- ⚠️ **Key management**: ¿dónde se guarda la clave? ¿appsettings? ¿Azure Key Vault? ¿variable de entorno? ¿archivo aparte?
- ⚠️ **Pérdida de clave = pérdida de todos los backups**
- ⚠️ **Rotación de clave**: si se cambia la clave, hay que re-cifrar todos los backups existentes
- ⚠️ **Compatibilidad con cloud**: si se cifra antes de subir a S3, el restore necesita la clave

**Enfoques**:

| Enfoque | Pros | Contras | Esfuerzo |
|---------|------|---------|----------|
| **A: Cifrado AES-256-GCM en .NET (streaming)** | Control total, sin dependencias externas, integrable en pipeline existente | Key management manual, overhead de desarrollo | Medio |
| **B: Usar pg_dump con pipe a gpg** | Se delega cifrado a herramienta madura, auditada | Dependencia de gpg en servidor, multiplataforma frágil (Windows), piping complejo | Medio |
| **C: Cifrado a nivel de disco (LUKS/BitLocker)** | Transparente a la app, sin cambios de código | No protege si el atacante tiene acceso al servidor corriendo, no aplica a cloud | Bajo (operaciones) |

**Recomendación: Enfoque A** — Cifrado AES-256-GCM en .NET con streaming. La clave se configura vía variable de entorno o `appsettings.json` (con advertencia de seguridad). Para producción real, migrar a Azure Key Vault / AWS KMS.

### 3. Cloud / External Storage

**Qué implica**: Los archivos de respaldo se suben a un almacenamiento externo (S3, Azure Blob, SFTP, o un segundo servidor).

**Componentes necesarios**:
- Interfaz `IBackupStorage`: `SaveAsync(stream, name)`, `GetAsync(name)`, `DeleteAsync(name)`, `ListAsync()`
- Implementación Local (existente, refactorizada a la interfaz)
- Implementación S3-compatible (AWS SDK)
- Implementación Azure Blob (Azure.Storage.Blobs)
- Integración con BackupEngine (subir post-dump) y Download (descargar antes de servir)
- Configuración de proveedor desde `RespaldoConfig` o nuevo endpoint

**Riesgos**:
- ⚠️ **Dependencia de red**: si el cloud está caído, el backup falla
- ⚠️ **Costos**: almacenamiento cloud, transferencia de datos
- ⚠️ **Credenciales**: managing AWS keys / Azure connection strings
- ⚠️ **Latencia**: backups grandes pueden tardar en subir, bloqueando el worker

**Enfoques**:

| Enfoque | Pros | Contras | Esfuerzo |
|---------|------|---------|----------|
| **A: Solo S3-compatible** | Más usado, soportado por AWS/MinIO/Wasabi/Ceph | Dependencia de AWS SDK (.NET pesado) | Alto |
| **B: Multi-proveedor (S3 + Azure + Local + SFTP)** | Flexible, adaptable a cualquier infraestructura | Muy complejo, overkill para el proyecto actual | Muy Alto |
| **C: Híbrido (Local + S3)** | Backup local inmediato + réplica cloud asíncrona | Complejidad de sincronización | Alto |

**Recomendación: No incluirlo ahora.** El cloud storage es el feature de menor prioridad. La mayoría de las implementaciones production-grade comienzan con backup local + copia periódica a otro medio. Se puede diferir a un cambio posterior.

### 4. Notificaciones

**Qué implica**: Alertar al admin cuando un backup falla o completa.

**Componentes necesarios**:
- Integración con `EmailClientService` existente (hoy es stub, pero la interfaz está)
- O alternativamente: notificación in-app vía un sistema de alertas
- Evento `BackupFailedEvent` → email "El respaldo programado falló: {razón}"
- Evento `BackupCompletedEvent` → opcional (log ya existe)

**Riesgos**:
- Bajo riesgo técnico. El principal riesgo es que `EmailClientService` sea stub y no esté configurado para producción real.

**Recomendación: Incluir en el próximo cambio si el impacto es bajo.** Es relativamente barato de implementar y aumenta significativamente la percepción de calidad.

---

## ¿Pertenecen Restore + Encryption + Cloud al Mismo Cambio?

**NO.** Se recomienda dividir en 2 cambios:

| | Cambio A: Restore + Notificaciones | Cambio B: Encripción + Cloud |
|---|---|---|
| **Prioridad** | 🔴 Alta | 🟡 Media |
| **Naturaleza** | Feature de seguridad/datos | Feature operacional/infra |
| **Riesgo** | Alto (operación destructiva) | Medio (key management, dependencias) |
| **Acoplamiento** | Bajo — no depende de otros cambios | Alto — cifrado+cloud comparten capa de storage |
| **Bloqueante para prod** | Sí — sin restore no hay recuperación | No — se puede operar sin cloud ni cifrado |
| **Esfuerzo estimado** | ~400-500 líneas | ~600-800 líneas |
| **Dependencias externas** | Ninguna | AWS SDK / Azure SDK + posible Key Vault |

### Razones para separar:

1. **Restore es una operación de datos, no de almacenamiento.** Su lógica (validación, ejecución de pg_restore, tracking de estado) es independiente de cómo o dónde se almacena el archivo.

2. **Cifrado y Cloud comparten la misma abstracción.** Ambos transforman la capa de `IBackupStorage`. Tiene sentido diseñarlos juntos: una implementación de cloud storage que cifra antes de subir, o un cifrador que funciona tanto para local como cloud.

3. **Restore tiene el perfil de riesgo más alto.** Merece un SDD cycle completo con diseño cuidadoso de seguridad, confirmación en UI, y validación. Mezclarlo con cifrado/cloud diluye la atención.

4. **El cifrado introduce complejidad de key management** que necesita diseño propio. No debería ser un "add-on" apurado en un cambio ya grande.

---

## Áreas Afectadas (Cambio A: Restore + Notificaciones)

| Archivo | Acción | Por qué |
|---------|--------|---------|
| `Domain/Entities/Respaldo.cs` | Modificar | Podría agregarse tipo de operación (Backup/Restore) o crear entidad separada `RestoreLog` |
| `Domain/Enums/EstadoRespaldo.cs` | Modificar (leve) | Podría reusarse o crear enum separado `EstadoRestore` |
| `Domain/Interfaces/IRespaldoRepository.cs` | Modificar | + `CreateRestoreLogAsync`, `GetRestoreLogsAsync` |
| `Domain/Interfaces/IRestoreEngine.cs` | **Crear** | Interfaz para motor de restauración |
| `Infrastructure/Services/RestoreEngine.cs` | **Crear** | Shell-out a pg_restore / sqlcmd -i con timeout |
| `Infrastructure/BackgroundJobs/RestoreBackgroundService.cs` | **Crear** | Channel consumer para restores |
| `Infrastructure/Services/IBackupNotificationService.cs` | **Crear** | Interfaz para notificaciones |
| `Infrastructure/Services/BackupEmailNotificationService.cs` | **Crear** | Implementación Email |
| `Application/Admin/Respaldos/Commands/RestoreRespaldo/` | **Crear** | Command + Handler + Validator |
| `Application/Admin/Respaldos/Queries/GetRestoreStatus/` | **Crear** | Query + Handler |
| `Application/Admin/Respaldos/DTOs/RestoreLogDto.cs` | **Crear** | DTO para tracking |
| `Api/Controllers/AdminRespaldosController.cs` | Modificar | + `POST /api/admin/respaldos/{id}/restore` + `GET /api/admin/respaldos/restores` |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modificar | + HostedService restore, + notification service |
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modificar | + `restoreRespaldo()`, `getRestoreLogs()` |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modificar | + botón "Restaurar" con confirmación, + historial de restores |
| `openspec/specs/admin-respaldos/spec.md` | Modificar | + requerimientos restore + notificaciones |

### Áreas Afectadas (Cambio B: Encripción + Cloud) — futuro

| Archivo | Acción | Por qué |
|---------|--------|---------|
| `Domain/Interfaces/IBackupStorage.cs` | **Crear** | Abstracción de almacenamiento |
| `Infrastructure/Services/BackupEncryptor.cs` | **Crear** | AES-256-GCM streaming |
| `Infrastructure/Services/LocalBackupStorage.cs` | **Crear** | Implementación local (refactor de lo actual) |
| `Infrastructure/Services/S3BackupStorage.cs` | **Crear** | Implementación S3 |
| `Infrastructure/Services/AzureBlobBackupStorage.cs` | **Crear** | Implementación Azure Blob |
| `Infrastructure/Configuration/BackupStorageSettings.cs` | **Crear** | Config de storage + cifrado |
| `Domain/Entities/RespaldoConfig.cs` | Modificar | + campos de storage provider |
| `Infrastructure/BackgroundJobs/RespaldoBackgroundService.cs` | Modificar | + paso de cifrado + subida post-dump |
| `Api/Controllers/AdminRespaldosController.cs` | Modificar | + endpoint GET download con descifrado |
| `Application/Admin/Respaldos/DTOs/RespaldoConfigDto.cs` | Modificar | + campos storage |
| `ui/src/pages/admin/RespaldoConfigForm.tsx` | Modificar | + selector storage provider + campos cloud |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modificar | + storage + encryptor registrations |

---

## Riesgos Operacionales y de Seguridad

### Riesgos Existentes (post-Phase 2)

| Riesgo | Severidad | Mitigación |
|--------|-----------|------------|
| **Path traversal en endpoint download** | 🔴 Alta | El endpoint `GET /{id}/download` sirve `PhysicalFile(respaldo.Ruta, ...)` sin validar que la ruta esté dentro de `OutputPath`. Un admin malicioso o un bug podría exponer archivos fuera del directorio de respaldos. |
| **Archivos sin cifrar en disco** | 🟡 Media | Los `.sql.gz` contienen toda la BD en texto plano comprimido. Si alguien accede al filesystem, tiene todos los datos. |
| **Sin límite de concurrencia en download** | 🟢 Baja | PhysicalFileResult usa IIS/Kestrel sendfile — eficiente, pero un admin podría saturar descargando múltiples archivos grandes. |
| **Sin validación de espacio en disco** | 🟡 Media | BackupEngine escribe sin verificar espacio disponible. Si el disco está lleno, el dump falla silenciosamente (exit code del proceso). |

### Riesgos del Restore Flow

| Riesgo | Severidad | Mitigación Propuesta |
|--------|-----------|---------------------|
| **Sobrescritura accidental de BD en producción** | 🔴 Alta | Confirmación obligatoria en UI: "Escriba el nombre del respaldo para confirmar". Opcional: deshabilitar restore si hay sesiones activas en la BD. |
| **Versión incompatible de pg_restore** | 🟡 Media | Validar versión de pg_restore vs servidor antes de ejecutar. Mostrar warning si no coinciden. |
| **Timeout en restore para BD grande** | 🟡 Media | Timeout configurable + chunking (no aplica a pg_restore, pero sí al tracking). |
| **Restore mientras hay backups corriendo** | 🟡 Media | El Channel separado permite ambos, pero debe validarse que no haya operaciones activas antes de restore. |
| **Pérdida del Channel de restore al reiniciar** | 🟢 Baja | El restore queda como Pendiente en BD. Similar al backup. |

### Riesgos del Cifrado + Cloud (futuro)

| Riesgo | Severidad | Mitigación Propuesta |
|--------|-----------|---------------------|
| **Pérdida de clave de cifrado** | 🔴 Alta | Copia de seguridad de la clave. Documentación clara. Opcional: Key Vault. |
| **Cloud storage caído** | 🟡 Media | Fallback a local + reintento programado. Política de retención en local para cubrir ventana de outage. |
| **Costos inesperados de cloud** | 🟢 Baja | Política de retención limita almacenamiento. Monitoreo de costos externo a la app. |
| **Exfiltración de datos via cloud** | 🟡 Media | Cifrar antes de subir (client-side encryption). La nube nunca ve data plana. |

---

## In-Scope vs Out-of-Scope

### Cambio A: admin-backups-restore (PRÓXIMO)

| Funcionalidad | In-Scope | Out-of-Scope |
|---------------|----------|--------------|
| Endpoint `POST /api/admin/respaldos/{id}/restore` | ✅ | |
| RestoreEngine (pg_restore / sqlcmd -i) | ✅ | |
| RestoreBackgroundService + Channel separado | ✅ | |
| Entidad/tabla RestoreLog para tracking | ✅ | |
| Tracking de estado en BD (Pendiente → EnProceso → Completado/Fallido) | ✅ | |
| Confirmación en UI antes de restore | ✅ | |
| Feedback visual de progreso en UI | ✅ | |
| Validación de path traversal en download endpoint | ✅ (fix existente) | |
| Notificación al admin en falla de backup programado | ✅ | |
| Notificación en restore completado/fallido | ✅ | |
| Health check endpoint para respaldos | | ✅ |
| Cifrado de archivos | | ✅ |
| Cloud storage | | ✅ |
| Restore dry-run / preview | | ✅ (nice-to-have) |
| Programación de restore automático | | ❌ (no aplicar) |

### Cambio B: admin-backups-storage-security (FUTURO)

| Funcionalidad | In-Scope | Out-of-Scope |
|---------------|----------|--------------|
| Abstracción `IBackupStorage` | ✅ | |
| Cifrado AES-256-GCM post-dump | ✅ | |
| Descifrado en download | ✅ | |
| Descifrado en restore | ✅ | |
| Implementación Local refactorizada | ✅ | |
| Implementación S3-compatible | ✅ | |
| Implementación Azure Blob | | ✅ (si no se usa) |
| Integración con RespaldoConfig (selector provider) | ✅ | |
| Key management (env / config / Key Vault) | ✅ | |
| Multi-cloud sync / replicación | | ✅ |
| Backup multi-artefacto (BD + files + config) | | ✅ |

---

## Decisiones Arquitectónicas Clave

| Decisión | Opciones | Recomendación | Razón |
|----------|----------|---------------|-------|
| Restore: Channel | Mismo vs separado | **Channel separado + RestoreBackgroundService** | No bloquear backups, concerns separados, fácil monitoreo |
| Restore: Entidad | Nueva tabla `RestoreLog` vs reusar `Respaldo` con tipo | **Nueva tabla RestoreLog** | Diferente lifecycle, diferentes estados, no mezclar en queries existentes |
| Restore: Engine | Nuevo vs extender BackupEngine | **RestoreEngine separado** | Comando diferente (pg_restore ≠ pg_dump), diferentes parámetros, diferente timeout |
| Notificaciones | Email vs in-app vs ambos | **Email (reusar EmailClientService existente)** | Ya existe la interfaz, patrón probado en el proyecto |
| Cifrado | AES-GCM streaming vs gpg vs disco | **AES-256-GCM streaming en .NET** | Sin dependencias externas, portátil Windows/Linux |
| Cloud | Solo S3 vs multi-proveedor | **S3-compatible como target** | AWS SDK maduro, soporta MinIO local y S3 real |
| Encripción + Cloud juntos | Mismo cambio vs separados | **MISMO cambio** | Comparten abstracción IBackupStorage: la implementación cloud debe cifrar antes de subir |

---

## Nombre Sugerido

### Próximo cambio

**`admin-backups-restore`**

Claro, accionable, indica exactamente qué contiene. Sigue el patrón `admin-backups-{feature}`.

Alternativa: `admin-backups-restore-notifications` (más descriptivo pero verboso).

### Cambio futuro

**`admin-backups-storage-security`**

Cubre tanto cifrado como cloud storage. "Storage" por la abstracción de almacenamiento, "Security" por el cifrado.

---

## Próximos Pasos Recomendados

1. **Fix de seguridad inmediato**: Validar path traversal en `GET /api/admin/respaldos/{id}/download` — asegurar que `respaldo.Ruta` esté dentro del directorio configurado `OutputPath`. Esto es un bug existente, no necesita SDD cycle.

2. **`sdd-propose` para `admin-backups-restore`** — Propuesta formal con:
   - Restore flow completo (endpoint, engine, background service, tracking)
   - Confirmación en UI
   - Notificaciones email en falla
   - Fix de path traversal

3. **`sdd-propose` para `admin-backups-storage-security`** (posterior) — Propuesta formal con:
   - Abstracción `IBackupStorage`
   - Cifrado AES-256-GCM
   - Implementación S3-compatible
   - Key management

---

## Ready for Proposal

✅ **Sí**. El análisis está completo. Se recomienda proceder con `admin-backups-restore` como el próximo cambio, dejando `admin-backups-storage-security` como cambio posterior.

**Resumen para el proposal**: Restore flow es el feature faltante más crítico. Sin restore, los respaldos existentes son solo archivos — no constituyen un plan de recuperación. El cambio es autónomo, no depende de cifrado ni cloud, y cabe dentro del budget de revisión (~400-500 líneas).
