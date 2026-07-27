# DocFlow Infinity — API Specification (Backend View)

> **Stack:** .NET 9 + ASP.NET Core | Clean Architecture (Domain / Application / Infrastructure / Api)
> **ORM:** EF Core 9 | **CQRS:** MediatR | **Validation:** FluentValidation | **Auth:** JWT Bearer + Refresh Tokens
> **DB:** PostgreSQL (dev) / SQL Server (prod)

---

## Table of Contents

1. [Inbox (Bandeja de Entrada)](#1-inbox-bandeja-de-entrada)
2. [Registro de Documentos](#2-registro-de-documentos)
3. [Consulta de Documentos](#3-consulta-de-documentos)
4. [Expedientes](#4-expedientes)
5. [Detalle de Documento](#5-detalle-de-documento)
6. [Documento Online](#6-documento-online)
7. [Despacho y Derivación](#7-despacho-y-derivación)
8. [Archivadores y Carpetas](#8-archivadores-y-carpetas)
9. [Reportes](#9-reportes)
10. [Proveedores](#10-proveedores)
11. [DocDigital (Gobierno Digital)](#11-docdigital-gobierno-digital)
12. [Email Corporativo](#12-email-corporativo)
13. [Facturas DTE](#13-facturas-dte)
14. [Seguridad y Autenticación](#14-seguridad-y-autenticación)
15. [OIRS](#15-oirs)
16. [Portal Ciudadano](#16-portal-ciudadano)
17. [RRHH](#17-rrhh)
18. [Firma Electrónica](#18-firma-electrónica)
19. [Marcaje de Tiempo](#19-marcaje-de-tiempo)
20. [Administración del Sistema](#20-administración-del-sistema)

---

## 1. Inbox (Bandeja de Entrada)

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/bandeja` | Listar documentos pendientes del usuario autenticado |
| POST | `/api/bandeja/{id:guid}/recibir` | Confirmar recepción de documento |
| POST | `/api/bandeja/{id:guid}/derivar` | Derivar documento a usuario/departamento |
| POST | `/api/bandeja/{id:guid}/reenviar` | Reenviar a otro destinatario |
| POST | `/api/bandeja/{id:guid}/devolver` | Devolver al originador |
| POST | `/api/bandeja/{id:guid}/archivar` | Archivar documento |
| POST | `/api/bandeja/{id:guid}/anular` | Anular documento |
| POST | `/api/bandeja/{id:guid}/destacar` | Marcar/desmarcar como destacado |

### GET /api/bandeja

**Query Parameters:**

| Parámetro | Tipo | Obligatorio | Descripción |
|-----------|------|-------------|-------------|
| subBandeja | string | No | `principal`, `docdigital`, `email`, `facturas`, `oc` |
| fechaDesde | date | No | Default: hoy - 30 días |
| fechaHasta | date | No | Default: hoy |
| busqueda | string | No | Full-text search |
| formato | string | No | FILTER adicional (REC, OFI, MEM, etc.) |
| numero | string | No | FILTER adicional |
| correlativo | int | No | FILTER adicional |
| materia | string | No | FILTER adicional |
| destinoInterno | string | No | FILTER adicional |
| pagina | int | No | Default: 1 |
| tamanoPagina | int | No | Default: 50 |
| ordenarPor | string | No | Ej: `fechaDocumento` |
| ordenAsc | bool | No | Default: false |

**Response `200 OK`:**
```json
{
  "items": [
    {
      "id": "guid",
      "correlativo": 1001,
      "formato": "REC",
      "numero": "1234",
      "fechaDocumento": "2026-04-01",
      "fechaIngreso": "2026-04-01T10:00:00Z",
      "remitente": "Juan Pérez",
      "destinatario": "María González",
      "estado": "Pendiente",
      "materia": "Solicitud de certificado",
      "prioridad": "Normal",
      "destacado": false,
      "indicadores": { "tieneTareas": true, "tieneImagen": false, "tieneAdjuntos": true, "tieneReferencias": false, "tieneObservaciones": false, "tieneFirma": false }
    }
  ],
  "totalItems": 150,
  "pagina": 1,
  "totalPaginas": 3
}
```

### POST /api/bandeja/{id}/derivar

**Request Body:**
```json
{
  "destinatarioId": "guid",
  "destinatarioTipo": "usuario | departamento",
  "observacion": "string (opcional)",
  "esParalela": false
}
```

**Response `200 OK`:** Movimiento creado.

**Response `400 Bad Request`:** Estado no permite derivación, destinatario inválido.

### POST /api/bandeja/{id}/recibir

**Request Body:** Empty.

**Response `200 OK`:** Estado actualizado a `Recibido`.

### POST /api/bandeja/{id}/archivar

**Request Body:** Empty.

**Response `200 OK`:** Estado actualizado a `Archivado`.

### POST /api/bandeja/{id}/anular

**Request Body:**
```json
{
  "motivo": "string (obligatorio)"
}
```

**Response `200 OK`:** Documento anulado.

### POST /api/bandeja/{id}/destacar

**Request Body:**
```json
{
  "destacado": true
}
```

**Response `200 OK`:** Estado `destacado` actualizado.

### Validaciones

- Solo documentos donde el usuario es destinatario o está en el flujo actual aparecen en su bandeja.
- `Derivar`: requiere que el documento esté en estado `Pendiente` o `Recibido`.
- `Recibir`: solo si estado == `Pendiente` y usuario es destinatario.
- `Anular`: no permitido si estado == `Firmado`, `Despachado`, `Cerrado` o `Archivado`.
- No se puede anular un documento ya firmado.

### Transiciones de Estado

```
Pendiente → [Recibir] → Recibido
Pendiente → [Derivar]  → Pendiente (cambia destinatario)
Pendiente → [Anular]   → Anulado
Recibido  → [Derivar]  → Pendiente
Recibido  → [Archivar] → Archivado
Recibido  → [Anular]   → Anulado
Cualquiera excepto Firmado/Despachado/Cerrado → [Anular] → Anulado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/bandeja | Administrador, Usuario, Operador, Ministro de Fe, Receptor, Firmante |
| POST .../recibir | Administrador, Usuario, Operador, Receptor |
| POST .../derivar | Administrador, Usuario, Operador, Receptor |
| POST .../reenviar | Administrador, Usuario, Operador |
| POST .../devolver | Administrador, Usuario, Operador |
| POST .../archivar | Administrador, Usuario, Operador |
| POST .../anular | Administrador |
| POST .../destacar | Administrador, Usuario, Operador |

### Integraciones

- Ninguna directa (los datos provienen del motor de documentos interno).

### Eventos

| Evento | Disparador | Destinatario |
|--------|------------|--------------|
| DocumentoDerivado | Derivar ejecutado | Nuevo destinatario (notificación in-app + email) |
| DocumentoRecibido | Recibir ejecutado | Originador |
| DocumentoDevuelto | Devolver ejecutado | Originador |
| DocumentoAnulado | Anular ejecutado | Todos los involucrados |

---

## 2. Registro de Documentos

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/documentos` | Crear nuevo documento |
| GET | `/api/documentos` | Listar documentos (con filtros) |
| GET | `/api/documentos/{id:guid}` | Obtener documento por ID |
| PUT | `/api/documentos/{id:guid}` | Actualizar documento |
| DELETE | `/api/documentos/{id:guid}` | Eliminar documento (soft delete) |

### POST /api/documentos

**Request Body:**
```json
{
  "formato": "REC | PAR | MEM | DES | CIR | INF | OFI | RES | ORD | CAR",
  "numero": "string (solo LLEGAN, opcional; CIRCULAN/SALEN auto-generado)",
  "fechaDocumento": "2026-04-01",
  "remitente": "string (obligatorio para LLEGAN)",
  "remitenteId": "guid (opcional, usuario interno)",
  "destinatarioId": "guid",
  "destinatarioExterno": "string (solo SALEN)",
  "materia": "string (obligatorio)",
  "categoriaId": "guid (opcional)",
  "subcategoriaId": "guid (opcional)",
  "prioridad": "Normal | Alta | Urgente",
  "clasificacion": "string (opcional)",
  "fechaVencimiento": "date (opcional)",
  "departamentoOriginadorId": "guid",
  "cite": "string (opcional)",
  "medioEnvio": "string (opcional)",
  "contactoNombre": "string (opcional)",
  "contactoRut": "string (opcional)",
  "contactoResponsable": "string (opcional)",
  "tareas": [
    {
      "titulo": "string",
      "descripcion": "string",
      "asignadoAId": "guid",
      "fechaLimite": "date",
      "prioridad": "Baja | Normal | Alta"
    }
  ],
  "referencias": [
    {
      "documentoId": "guid",
      "tipo": "Relacionado | Deriva de | Deriva a",
      "descripcion": "string"
    }
  ]
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "correlativo": 1042,
  "formato": "OFI",
  "numero": "2026-0042",
  "fechaDocumento": "2026-04-01",
  "estado": "Borrador | Pendiente",
  "materia": "...",
  "fechaCreacion": "2026-04-01T10:00:00Z"
}
```

**Response `400 Bad Request`:**
```json
{
  "type": "ValidationFailure",
  "errors": {
    "formato": ["El formato es obligatorio"],
    "materia": ["La materia es obligatoria"],
    "remitente": ["El remitente es obligatorio para formato LLEGAN"]
  }
}
```

### GET /api/documentos

**Query Parameters:** Mismos que Consulta de Documentos (ver módulo 3).

**Response `200 OK`:** Lista paginada de documentos (misma estructura que bandeja).

### PUT /api/documentos/{id}

**Request Body:** Mismos campos que POST (todos opcionales para merge parcial).

**Response `200 OK`:** Documento actualizado.

### DELETE /api/documentos/{id}

**Response `204 No Content`** (soft delete: `IsDeleted = true`).

**Response `400 Bad Request`:** No se puede eliminar documento con estado `Firmado`, `Despachado` o `Cerrado`.

### Validaciones

- **Por flujo LLEGAN (REC, PAR):** `remitente` obligatorio, `numero` obligatorio (externo).
- **Por flujo CIRCULAN (MEM, DES, CIR, INF):** `numero` y `fechaDocumento` auto-generados. `destinatarioId` obligatorio.
- **Por flujo SALEN (OFI, RES, ORD, CAR):** `numero` y `fechaDocumento` auto-generados. `destinatarioExterno` obligatorio. Requiere firma electrónica para transitar a Despachado.
- Formato debe ser uno de los 10 permitidos.
- Si `prioridad == Alta | Urgente`, fechaVencimiento es obligatoria.
- Número correlativo auto-incremental por año y formato.
- Cite: si se provee, debe ser único.
- RUT (contactoRut): validación con dígito verificador chileno.

### Transiciones de Estado

```
LLEGAN:
  [Crear] → Pendiente → [Recibir] → Recibido → [Derivar] → En Proceso → [Cerrar] → Cerrado

CIRCULAN:
  [Crear] → Borrador → [Enviar] → En Proceso → [Firmar] → Firmado → [Despachar] → Despachado

SALEN:
  [Crear] → Borrador → [Enviar] → En Proceso → [Firmar] → Firmado → [Despachar] → Despachado Exterior

Anulado ← desde cualquier estado excepto Firmado/Despachado/Cerrado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST /api/documentos | Administrador, Usuario, Operador |
| GET /api/documentos | Administrador, Usuario, Operador, Ministro de Fe, Receptor, Firmante |
| GET /api/documentos/{id} | Administrador, Usuario, Operador, Ministro de Fe, Receptor, Firmante |
| PUT /api/documentos/{id} | Administrador, Usuario, Operador (solo si es creador o admin) |
| DELETE /api/documentos/{id} | Administrador |

### Integraciones

- Ninguna directa en creación, pero puede activar integraciones post-creación.

### Eventos

| Evento | Disparador |
|--------|------------|
| DocumentoCreado | POST /api/documentos exitoso |
| DocumentoActualizado | PUT /api/documentos/{id} exitoso |
| DocumentoEliminado | DELETE /api/documentos/{id} exitoso |

---

## 3. Consulta de Documentos

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/documentos` | Búsqueda avanzada con filtros, paginación y ordenamiento |
| GET | `/api/documentos/exportar` | Exportar resultados (Excel / PDF) |

### GET /api/documentos

**Query Parameters:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| fechaDesde | date | Fecha inicial (filtro por fechaDocumento) |
| fechaHasta | date | Fecha final |
| formato | string | Código de formato (REC, OFI, MEM, etc.) |
| numero | string | Número externo del documento |
| correlativo | int | Correlativo DocFlow |
| correlativoDesde | int | Rango correlativo inicio |
| correlativoHasta | int | Rango correlativo fin |
| remitente | string | Búsqueda parcial |
| destinatario | string | Búsqueda parcial |
| materia | string | Full-text search |
| estado | string | Estado actual del documento |
| departamentoId | guid | Departamento originador |
| categoriaId | guid | Categoría |
| subcategoriaId | guid | Subcategoría |
| prioridad | string | Normal, Alta, Urgente |
| incluirEliminados | bool | Default: false |
| ordenarPor | string | Columna para ordenar |
| ordenAsc | bool | Default: true |
| pagina | int | Default: 1 |
| tamanoPagina | int | Default: 50 (max: 200) |

### GET /api/documentos/exportar

**Query Parameters:** Mismos filtros que GET /api/documentos.

**Query Parameters adicionales:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| formato | string | `excel` o `pdf` |

**Response `200 OK`:** Binary file (Content-Type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` o `application/pdf`).

### Response Schema (GET /api/documentos)

```json
{
  "items": [
    {
      "correlativo": 1001,
      "fechaIngreso": "2026-04-01T10:00:00Z",
      "formato": "OFI",
      "numero": "2026-0042",
      "remitente": "Departamento Legal",
      "destinatario": "María González",
      "estado": "En Proceso",
      "fechaDocumento": "2026-03-28",
      "prioridad": "Normal",
      "departamento": "Legal",
      "categoria": "UASG"
    }
  ],
  "totalItems": 342,
  "pagina": 1,
  "totalPaginas": 7
}
```

### Validaciones

- `fechaDesde` y `fechaHasta` si se usan juntos: fechaDesde <= fechaHasta.
- Rango máximo de búsqueda sin filtros: 1 año (evitar queries sin índice).
- `pagina` >= 1, `tamanoPagina` entre 1 y 200.

### Transiciones de Estado

N/A (módulo de solo lectura).

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/documentos | Administrador, Usuario, Operador, Ministro de Fe, Receptor, Firmante |
| GET /api/documentos/exportar | Administrador, Usuario, Operador, Ministro de Fe, Receptor, Firmante |

### Integraciones

- Ninguna.

### Eventos

- Ninguno.

---

## 4. Expedientes

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/expedientes` | Listar expedientes |
| POST | `/api/expedientes` | Crear expediente |
| GET | `/api/expedientes/{id:guid}` | Obtener expediente con resumen |
| PUT | `/api/expedientes/{id:guid}` | Actualizar expediente |
| GET | `/api/expedientes/{id:guid}/documentos` | Documentos vinculados (tree view) |
| POST | `/api/expedientes/{id:guid}/documentos` | Vincular documento al expediente |
| DELETE | `/api/expedientes/{id:guid}/documentos/{docId}` | Desvincular documento |
| POST | `/api/expedientes/{id:guid}/hitos` | Crear hito/carpeta |
| PUT | `/api/expedientes/{id:guid}/hitos/{hitoId}` | Actualizar hito |
| POST | `/api/expedientes/{id:guid}/hitos/{hitoId}/completar` | Marcar hito como completado |
| GET | `/api/expedientes/{id:guid}/tareas` | Listar tareas del expediente |
| POST | `/api/expedientes/{id:guid}/tareas` | Crear tarea en expediente |
| PUT | `/api/expedientes/{id:guid}/tareas/{tareaId}` | Actualizar tarea |
| GET | `/api/expedientes/{id:guid}/bitacora` | Bitácora de actividades |
| GET | `/api/expedientes/{id:guid}/historial` | Historial de cambios |
| GET | `/api/expedientes/{id:guid}/referencias` | Referencias a otros expedientes |
| POST | `/api/expedientes/{id:guid}/referencias` | Agregar referencia |
| DELETE | `/api/expedientes/{id:guid}/referencias/{refId}` | Eliminar referencia |
| GET | `/api/expedientes/{id:guid}/adjuntos` | Listar adjuntos |
| POST | `/api/expedientes/{id:guid}/adjuntos` | Subir adjunto |
| DELETE | `/api/expedientes/{id:guid}/adjuntos/{adjId}` | Eliminar adjunto |
| POST | `/api/expedientes/{id:guid}/compartir` | Compartir expediente con usuarios |
| PUT | `/api/expedientes/{id:guid}/estado` | Cambiar estado |

### POST /api/expedientes

**Request Body:**
```json
{
  "nombre": "string (obligatorio)",
  "descripcion": "string (opcional)",
  "categoria": "string (opcional)",
  "etiquetas": ["string"]
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "nombre": "...",
  "estado": "Pendiente",
  "fechaCreacion": "2026-04-01T10:00:00Z",
  "usuarioCreador": { "id": "guid", "nombre": "Admin" },
  "totalDocumentos": 0,
  "totalTareas": 0
}
```

### POST /api/expedientes/{id}/documentos

**Request Body:**
```json
{
  "documentoId": "guid",
  "hitoId": "guid (opcional)"
}
```

### POST /api/expedientes/{id}/compartir

**Request Body:**
```json
{
  "usuarioIds": ["guid"],
  "permiso": "lectura | escritura"
}
```

### PUT /api/expedientes/{id}/estado

**Request Body:**
```json
{
  "estado": "Pendiente | Proceso | Cerrado"
}
```

### Validaciones

- Nombre del expediente obligatorio (max 200 chars).
- No se pueden vincular documentos duplicados.
- Hito: `nombre` obligatorio.
- Tarea: `titulo` y `asignadoAId` obligatorios.
- No se puede cambiar a `Cerrado` si hay tareas pendientes.
- Bitácora y historial: solo lectura, registrados automáticamente por el sistema.
- Referencias: validar que el expediente referenciado existe.

### Transiciones de Estado

```
[Crear] → Pendiente → [Iniciar] → Proceso → [Cerrar] → Cerrado
Pendiente → [Cerrar] → Cerrado (forzado por admin)
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/expedientes | Administrador, Usuario, Operador |
| POST /api/expedientes | Administrador, Usuario, Operador |
| GET /api/expedientes/{id} | Administrador, Usuario, Operador (+ compartidos) |
| PUT /api/expedientes/{id} | Administrador, Usuario, Operador (creador) |
| POST .../documentos | Administrador, Usuario, Operador |
| DELETE .../documentos | Administrador, Usuario, Operador |
| POST .../compartir | Administrador (o creador del expediente) |
| PUT .../estado | Administrador (o creador) |

### Integraciones

- Ninguna.

### Eventos

| Evento | Disparador |
|--------|------------|
| ExpedienteCreado | POST exitoso |
| DocumentoVinculado | POST /documentos exitoso |
| DocumentoDesvinculado | DELETE /documentos exitoso |
| EstadoExpedienteCambiado | PUT /estado exitoso |
| TareaCreada | POST /tareas exitoso |
| HitoCompletado | POST /hitos/{id}/completar exitoso |

---

## 5. Detalle de Documento

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/documentos/{id:guid}` | Información completa del documento |
| GET | `/api/documentos/{id:guid}/adjuntos` | Listar adjuntos |
| POST | `/api/documentos/{id:guid}/adjuntos` | Subir adjunto |
| DELETE | `/api/documentos/{id:guid}/adjuntos/{adjId:guid}` | Eliminar adjunto |
| GET | `/api/documentos/{id:guid}/tareas` | Listar tareas vinculadas |
| POST | `/api/documentos/{id:guid}/tareas` | Crear tarea |
| PUT | `/api/documentos/{id:guid}/tareas/{tareaId:guid}` | Actualizar tarea (estado, nota, doc respuesta) |
| GET | `/api/documentos/{id:guid}/observaciones` | Listar observaciones |
| POST | `/api/documentos/{id:guid}/observaciones` | Agregar observación |
| PUT | `/api/documentos/{id:guid}/observaciones/{obsId:guid}` | Editar observación propia |
| DELETE | `/api/documentos/{id:guid}/observaciones/{obsId:guid}` | Eliminar observación propia |
| GET | `/api/documentos/{id:guid}/referencias` | Listar referencias (directas + inversas) |
| POST | `/api/documentos/{id:guid}/referencias` | Agregar referencia |
| DELETE | `/api/documentos/{id:guid}/referencias/{refId:guid}` | Eliminar referencia |
| GET | `/api/documentos/{id:guid}/historial` | Ver historial de cambios |
| GET | `/api/documentos/{id:guid}/historial/exportar` | Exportar historial a PDF/Excel |
| PUT | `/api/documentos/{id:guid}/responsable` | Cambiar responsable del documento |

### GET /api/documentos/{id}

**Response `200 OK`:**
```json
{
  "id": "guid",
  "correlativo": 1042,
  "formato": "OFI",
  "numero": "2026-0042",
  "estado": "En Proceso",
  "categoria": "UASG",
  "subcategoria": "COMPRAS",
  "prioridad": "Normal",
  "clasificacion": "ORDINARIO",
  "departamentoOriginador": { "id": "guid", "nombre": "Legal" },
  "remitente": "Juan Pérez",
  "destinatarios": [
    { "id": "guid", "nombre": "María González", "tipo": "interno" }
  ],
  "destinatarioExterno": "Proveedor ABC SpA",
  "materia": "Solicitud de cotización",
  "origen": "Interno",
  "destinoDescripcion": "Externo",
  "fechas": {
    "origen": "2026-03-28",
    "ingreso": "2026-04-01T10:00:00Z",
    "recepcion": "2026-04-02T09:30:00Z",
    "envio": null,
    "vencimiento": "2026-05-01"
  },
  "formasEnvio": {
    "medio": "Email",
    "nombre": "Contacto ABC",
    "rut": "76.123.456-7",
    "responsable": "Juan Pérez"
  },
  "usuarioCreador": { "id": "guid", "nombre": "Admin" },
  "fechaCreacion": "2026-04-01T10:00:00Z"
}
```

### POST /api/documentos/{id}/adjuntos

**Request:** `multipart/form-data` con campo `file` (max 25 MB).

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| tipoDocumento | string | `documento_online`, `adjunto` |

**Response `201 Created`:**
```json
{
  "id": "guid",
  "nombre": "informe.pdf",
  "tamano": 245760,
  "tipoMime": "application/pdf",
  "fechaCarga": "2026-04-01T10:00:00Z",
  "usuario": { "id": "guid", "nombre": "Admin" }
}
```

### POST /api/documentos/{id}/tareas

**Request Body:**
```json
{
  "titulo": "string (obligatorio)",
  "descripcion": "string (opcional)",
  "asignadoAId": "guid (obligatorio)",
  "fechaLimite": "date (opcional)",
  "prioridad": "Baja | Normal | Alta"
}
```

**Response `201 Created`:** Tarea creada.

### PUT /api/documentos/{id}/tareas/{tareaId}

**Request Body:**
```json
{
  "estado": "Pendiente | EnProgreso | Completada",
  "notaCompletacion": "string (opcional, solo si estado=Completada)",
  "documentoRespuestaId": "guid (opcional)"
}
```

### POST /api/documentos/{id}/observaciones

**Request Body:**
```json
{
  "contenido": "string (obligatorio)",
  "tipo": "publica | privada | interna"
}
```

### POST /api/documentos/{id}/referencias

**Request Body:**
```json
{
  "documentoReferenciaId": "guid (obligatorio)",
  "tipo": "Relacionado | Deriva de | Deriva a",
  "descripcion": "string (opcional)"
}
```

### PUT /api/documentos/{id}/responsable

**Request Body:**
```json
{
  "responsableId": "guid"
}
```

### Validaciones

- **Adjuntos:** tamaño máximo 25 MB por archivo. Formatos permitidos: PDF, DOCX, XLSX, JPG, PNG, XML.
- **Tareas:** `estado` debe ser válido. `notaCompletacion` solo en transición a Completada.
- **Observaciones:** privadas solo visibles para el creador. Internas visibles para el departamento. Públicas visibles para todos con acceso.
- **Referencias:** validar que documentoReferenciaId existe. No auto-referencia.
- **Cambio responsable:** solo admin o creador del documento.
- **Historial:** solo lectura. Se registra automáticamente cada cambio de campo, cambio de estado, derivación, adjunto, tarea, observación.

### Transiciones de Estado

N/A para los sub-recursos. Las transiciones de estado del documento se manejan via Bandeja (módulo 1) y Derivación (módulo 7).

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/documentos/{id} | Todos los roles autenticados |
| GET .../adjuntos | Todos los roles |
| POST .../adjuntos | Administrador, Usuario, Operador |
| DELETE .../adjuntos | Administrador, Usuario, Operador |
| GET .../tareas | Todos los roles |
| POST .../tareas | Administrador, Usuario, Operador |
| PUT .../tareas/{id} | Administrador, Usuario, Operador (asignado o creador) |
| GET .../observaciones | Todos los roles (según tipo) |
| POST .../observaciones | Administrador, Usuario, Operador |
| PUT/DELETE .../observaciones/{id} | Creador de la observación o admin |
| GET .../referencias | Todos los roles |
| POST/DELETE .../referencias | Administrador, Usuario, Operador |
| GET .../historial | Todos los roles |
| PUT .../responsable | Administrador |

### Integraciones

- **File Storage:** LocalFileStorageService (sistema de archivos o blob storage).

### Eventos

| Evento | Disparador |
|--------|------------|
| AdjuntoSubido | POST /adjuntos exitoso |
| AdjuntoEliminado | DELETE /adjuntos exitoso |
| TareaCreada | POST /tareas exitoso |
| TareaCompletada | PUT /tareas/{id} con estado=Completada |
| ObservacionAgregada | POST /observaciones exitoso |
| ReferenciaAgregada | POST /referencias exitoso |

---

## 6. Documento Online

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/documentos/{id:guid}/online` | Obtener estado y URL del documento online |
| POST | `/api/documentos/{id:guid}/online` | Crear documento online desde plantilla |
| PUT | `/api/documentos/{id:guid}/online` | Guardar contenido del documento online |
| GET | `/api/documentos/{id:guid}/online/exportar` | Exportar a PDF |
| GET | `/api/documentos/{id:guid}/online/versiones` | Historial de versiones |
| POST | `/api/documentos/{id:guid}/online/versiones/{versionId}/restaurar` | Restaurar versión |

### GET /api/documentos/{id}/online

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| modo | string | `edicion` o `vista` (default: vista) |

**Response `200 OK`:**
```json
{
  "documentoId": "guid",
  "plantillaUrl": "https://storage/plantillas/RESOLUCION.docx",
  "documentoUrl": "https://storage/documentos/guid.docx",
  "estado": "borrador | guardado | firmado",
  "puedeEditar": true,
  "versionActual": 3
}
```

### POST /api/documentos/{id}/online

**Request Body:** Empty (usa la plantilla asociada al `formato` del documento).

**Response `201 Created`:**
```json
{
  "documentoUrl": "https://storage/documentos/guid.docx",
  "version": 1,
  "estado": "borrador"
}
```

**Response `400 Bad Request`:**
```json
{
  "error": "No hay plantilla disponible para el formato RESOLUCION. Editor en blanco."
}
```

### PUT /api/documentos/{id}/online

**Request:** `multipart/form-data` con campo `file` (archivo .docx) o JSON con `contenidoBase64`.

**Request Body (JSON):**
```json
{
  "contenidoBase64": "base64-encoded-docx"
}
```

**Response `200 OK`:**
```json
{
  "version": 4,
  "estado": "guardado",
  "documentoUrl": "https://storage/documentos/guid_v4.docx"
}
```

### GET /api/documentos/{id}/online/exportar?formato=pdf

**Response `200 OK`:** Binary file stream (Content-Type: `application/pdf`).

### POST /api/documentos/{id}/online/versiones/{versionId}/restaurar

**Response `200 OK`:**
```json
{
  "version": 5,
  "documentoUrl": "https://storage/documentos/guid_v5.docx"
}
```

### Validaciones

- Solo se puede editar si estado != `firmado`.
- `contenidoBase64` max 50 MB (base64).
- Archivo .docx subido: validar MIME type y extensión.
- Plantilla vinculada al `Formato` del documento en configuración de sistema.
- Si no hay plantilla, se crea documento vacío con warning.
- Al guardar, se crea automáticamente una nueva versión.
- Número máximo de versiones: 100 (purga automática de las más antiguas).

### Transiciones de Estado (Documento Online)

```
borrador → [Guardar] → guardado
guardado → [Guardar] → guardado (nueva versión)
guardado → [Firmar] → firmado (vía FirmaGob, módulo 18)
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/documentos/{id}/online | Administrador, Usuario, Operador |
| POST /api/documentos/{id}/online | Administrador, Usuario, Operador |
| PUT /api/documentos/{id}/online | Administrador, Usuario, Operador (solo si tiene permiso de edición) |
| GET .../exportar | Todos los roles autenticados |
| GET .../versiones | Administrador, Usuario, Operador |
| POST .../versiones/{id}/restaurar | Administrador |

### Integraciones

- **ACEOFFIX:** Editor Word embebido en navegador (frontend).
- **File Storage:** Almacenamiento de plantillas y documentos editados.
- **Conversión PDF:** Servicio de conversión docx → PDF.

### Eventos

| Evento | Disparador |
|--------|------------|
| DocumentoOnlineCreado | POST /online exitoso |
| DocumentoOnlineGuardado | PUT /online exitoso |
| VersionRestaurada | POST /versiones/{id}/restaurar exitoso |

---

## 7. Despacho y Derivación

### Endpoints

Este módulo reutiliza los endpoints de Bandeja (módulo 1) y añade los específicos de despacho y flujos especializados.

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/documentos/{id:guid}/despachar` | Despachar documento al exterior |
| POST | `/api/documentos/{id:guid}/enviar-op` | Enviar a Oficina de Partes |
| GET | `/api/documentos/{id:guid}/movimientos` | Tracking completo de movimientos |
| GET | `/api/documentos/{id:guid}/workflow` | Estado del workflow actual |
| POST | `/api/documentos/{id:guid}/workflow/aprobar` | Aprobar en workflow |
| POST | `/api/documentos/{id:guid}/workflow/rechazar` | Rechazar en workflow |

### POST /api/documentos/{id}/despachar

**Request Body:**
```json
{
  "medio": "fisico | email | docdigital",
  "destinatarioExterno": "string",
  "direccion": "string (opcional, si medio=fisico)",
  "email": "string (opcional, si medio=email)",
  "observacion": "string (opcional)"
}
```

**Response `200 OK`:**
```json
{
  "id": "guid",
  "estado": "Despachado",
  "fechaDespacho": "2026-04-01T10:00:00Z"
}
```

**Response `400 Bad Request`:**
- Documento no está firmado (requiere firma para SALEN).
- Falta destinatario externo.

### POST /api/documentos/{id}/enviar-op

**Request Body:**
```json
{
  "observacion": "string (opcional)"
}
```

**Response `200 OK`:** Estado cambiado a `OficinaPartes`.

### GET /api/documentos/{id}/movimientos

**Response `200 OK`:**
```json
{
  "movimientos": [
    {
      "fecha": "2026-04-01T10:00:00Z",
      "accion": "Derivar",
      "de": { "id": "guid", "nombre": "Juan Pérez" },
      "para": { "id": "guid", "nombre": "María González" },
      "observacion": "Para revisión",
      "tipo": "derivacion | recepcion | devolucion | despacho | firma"
    }
  ],
  "plazoAlerta": false,
  "diasEnEstado": 5
}
```

### POST /api/documentos/{id}/workflow/aprobar

**Request Body:**
```json
{
  "observacion": "string (opcional)",
  "accion": "aprobar | solicitar_cambios"
}
```

### POST /api/documentos/{id}/workflow/rechazar

**Request Body:**
```json
{
  "motivo": "string (obligatorio)"
}
```

### Validaciones

- **Despachar:** solo si estado == `Firmado` y formato es SALEN (OFI, RES, ORD, CAR).
- **Oficina Partes:** solo usuarios con rol Operador (Oficina Partes) pueden ejecutar despacho exterior.
- **Flujos especializados:** validar secuencia de roles según tipo de flujo.
- No se puede despachar sin destinatario externo.
- Derivaciones paralelas: se crean múltiples movimientos, cada uno con su propio receptor.

### Transiciones de Estado

```
Flujo Principal:
  Borrador → [Enviar] → En Proceso → [Firmar] → Firmado → [OP] → OficinaPartes → [Despachar] → Despachado → [Cerrar] → Cerrado

Flujos Especializados:
  Decreto Pagos:     Borrador → Revisión → Aprobado → Firmado → OP → Despachado
  Pago Facturas:     Solicitud → Validación → Aprobado → Tesorería → Pagado
  Decretos Personal: RRHH → Revisión → Director → Firmado → OP → Despachado
  Visación Bases:    Preparar → Comité → Fiscal → Firmado → Publicado
  Transp. Activa:    Publicar → Validar → Portal
  Transp. Pasiva:    Recibir → Analizar → Responder → Notificar → Cerrado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST .../despachar | Administrador, Operador (Oficina Partes) |
| POST .../enviar-op | Administrador, Usuario, Operador |
| GET .../movimientos | Administrador, Usuario, Operador |
| GET .../workflow | Administrador, Usuario, Operador |
| POST .../workflow/aprobar | Según flujo (Revisor, Aprobador, Director, etc.) |
| POST .../workflow/rechazar | Según flujo |

### Integraciones

- **DocDigital:** Despacho electrónico a organismos del Estado.
- **Email:** Despacho por correo electrónico.
- **FirmaGob:** Firma electrónica pre-despacho.

### Eventos

| Evento | Disparador |
|--------|------------|
| DocumentoDespachado | POST /despachar exitoso |
| DocumentoEnviadoOP | POST /enviar-op exitoso |
| WorkflowAvanzado | POST /workflow/aprobar exitoso |
| WorkflowRechazado | POST /workflow/rechazar exitoso |
| PlazoAlerta | Alerta automática al acercarse fecha vencimiento |

---

## 8. Archivadores y Carpetas

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/archivadores` | Listar archivadores |
| POST | `/api/archivadores` | Crear archivador |
| GET | `/api/archivadores/{id:guid}` | Obtener archivador con contenido |
| PUT | `/api/archivadores/{id:guid}` | Actualizar archivador |
| POST | `/api/archivadores/{id:guid}/prestamo` | Registrar préstamo |
| POST | `/api/archivadores/{id:guid}/devolucion` | Registrar devolución |
| GET | `/api/archivadores/prestamos-activos` | Listar préstamos activos |
| GET | `/api/archivadores/exportar-inventario` | Exportar inventario |

### POST /api/archivadores

**Request Body:**
```json
{
  "anio": 2026,
  "mes": 4,
  "caja": "C-001",
  "kardex": "K-2026-001",
  "descripcion": "Documentos Depto. Legal - Abril 2026",
  "documentosIds": ["guid"]
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "anio": 2026,
  "mes": 4,
  "caja": "C-001",
  "estado": "Archivado",
  "totalDocumentos": 12
}
```

### POST /api/archivadores/{id}/prestamo

**Request Body:**
```json
{
  "documentoId": "guid",
  "usuarioPrestatarioId": "guid",
  "observacion": "string (opcional)"
}
```

**Response `200 OK`:**
```json
{
  "id": "guid",
  "fechaPrestamo": "2026-04-01T10:00:00Z",
  "fechaDevolucionEstimada": "2026-05-01",
  "estado": "En préstamo"
}
```

### POST /api/archivadores/{id}/devolucion

**Request Body:**
```json
{
  "prestamoId": "guid",
  "observacion": "string (opcional)"
}
```

### Validaciones

- Año, mes, caja/kardex: combinación única.
- No se puede prestar un documento ya en préstamo.
- Un archivador completo puede estar en préstamo (todos sus documentos).
- Préstamo > 30 días genera alerta de vencimiento.

### Transiciones de Estado

```
Archivador:
  [Crear] → Archivado
  [Prestar] → En préstamo
  [Devolver] → Archivado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/archivadores | Administrador, Usuario, Operador |
| POST /api/archivadores | Administrador |
| GET /api/archivadores/{id} | Administrador, Usuario, Operador |
| PUT /api/archivadores/{id} | Administrador |
| POST .../prestamo | Administrador, Usuario, Operador |
| POST .../devolucion | Administrador, Usuario, Operador |
| GET .../prestamos-activos | Administrador |
| GET .../exportar-inventario | Administrador, Usuario, Operador |

### Integraciones

- **Exportación:** Generación de Excel/PDF.

### Eventos

| Evento | Disparador |
|--------|------------|
| ArchivadorCreado | POST exitoso |
| PrestamoRegistrado | POST /prestamo exitoso |
| DevolucionRegistrada | POST /devolucion exitoso |
| PrestamoVencido | Alarma automática si fecha > 30 días |

---

## 9. Reportes

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/reportes` | Solicitar generación de reporte |
| GET | `/api/reportes` | Listar reportes generados (historial) |
| GET | `/api/reportes/{id:guid}/descargar` | Descargar reporte generado |
| DELETE | `/api/reportes/{id:guid}` | Eliminar reporte |

### POST /api/reportes

**Request Body:**
```json
{
  "tipo": "correlativos | rango-fechas | despacho-interno | diario | mensual | documentos-no-recibidos | personalizado",
  "filtros": {
    "fechaDesde": "2026-01-01",
    "fechaHasta": "2026-04-01",
    "formato": "OFI | REC | MEM | null (todos)",
    "departamentoId": "guid (opcional)",
    "correlativoDesde": 1,
    "correlativoHasta": 5000,
    "estado": "string (opcional)",
    "usuarioId": "guid (opcional)"
  },
  "formatoSalida": "pantalla | excel | pdf",
  "programar": {
    "activo": false,
    "frecuencia": "diario | semanal | mensual",
    "proximaEjecucion": "2026-05-01T08:00:00Z"
  }
}
```

**Response `202 Accepted` (síncrono) o `200 OK`:**
```json
{
  "id": "guid",
  "tipo": "correlativos",
  "estado": "completado | procesando",
  "fechaGeneracion": "2026-04-01T10:00:00Z",
  "urlDescarga": "/api/reportes/guid/descargar",
  "tamano": 245760
}
```

### GET /api/reportes/{id}/descargar

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| formato | string | `excel` o `pdf` (debe coincidir con el generado) |

**Response `200 OK`:** Binary file.

### Validaciones

- Rango de fechas obligatorio para todos los tipos excepto `correlativos`.
- `correlativoDesde` <= `correlativoHasta`.
- Frecuencia de programación: solo admin puede programar reportes.
- Los reportes se purgan automáticamente después de 30 días.
- Reportes concurrentes: máximo 3 generaciones simultáneas por usuario.

### Transiciones de Estado

```
[Solicitar] → Pendiente → [Procesar] → Completado → [Descargar]
                                      → Error
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST /api/reportes | Administrador, Usuario, Operador |
| GET /api/reportes | Administrador, Usuario, Operador |
| GET .../reportes/{id}/descargar | Administrador, Usuario, Operador |
| DELETE /api/reportes/{id} | Administrador |
| POST .../reportes (con programación) | Administrador |

### Integraciones

- **Export Engine:** Servicio interno para generación de Excel (ClosedXML) y PDF (QuestPDF o similar).

### Eventos

| Evento | Disparador |
|--------|------------|
| ReporteGenerado | POST exitoso (síncrono) |
| ReporteProgramado | Reporte automático ejecutado por scheduler |

---

## 10. Proveedores

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/proveedores` | Listar proveedores |
| POST | `/api/proveedores` | Crear proveedor |
| GET | `/api/proveedores/{id:guid}` | Obtener proveedor |
| PUT | `/api/proveedores/{id:guid}` | Actualizar proveedor |
| PUT | `/api/proveedores/{id:guid}/activar` | Activar proveedor |
| PUT | `/api/proveedores/{id:guid}/desactivar` | Desactivar proveedor |
| GET | `/api/proveedores/{id:guid}/historial` | Historial de transacciones |
| GET | `/api/proveedores/verificar-rut` | Verificar RUT contra ChileProveedor |

### POST /api/proveedores

**Request Body:**
```json
{
  "rut": "76.123.456-7 (obligatorio)",
  "razonSocial": "Proveedor ABC SpA (obligatorio)",
  "giro": "Servicios informáticos",
  "direccion": "Av. Principal 123",
  "comuna": "Santiago",
  "telefono": "+56 2 1234 5678",
  "email": "contacto@proveedor.cl",
  "contactoNombre": "Juan Pérez",
  "contactoCargo": "Gerente Comercial"
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "rut": "76.123.456-7",
  "razonSocial": "Proveedor ABC SpA",
  "estado": "Activo",
  "fechaCreacion": "2026-04-01T10:00:00Z",
  "verificadoChileProveedor": true
}
```

### GET /api/proveedores/verificar-rut

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| rut | string | RUT a verificar (obligatorio) |

**Response `200 OK`:**
```json
{
  "rut": "76.123.456-7",
  "encontrado": true,
  "datos": {
    "razonSocial": "Proveedor ABC SpA",
    "giro": "Servicios informáticos",
    "direccion": "Av. Principal 123",
    "estadoRegistro": "Activo"
  }
}
```

### Validaciones

- RUT: obligatorio, formato chileno con dígito verificador, único en el sistema.
- Razón social: obligatorio, max 200 chars.
- Email: formato válido si se provee.
- No se puede eliminar un proveedor (solo desactivar).
- RUT duplicado → 409 Conflict.
- RUT inválido (DV incorrecto) → 400 Bad Request.

### Transiciones de Estado

```
[Crear] → Activo
[Desactivar] → Inactivo ← [Activar] → Activo
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/proveedores | Administrador, Usuario, Operador |
| POST /api/proveedores | Administrador, Operador |
| GET /api/proveedores/{id} | Administrador, Usuario, Operador |
| PUT /api/proveedores/{id} | Administrador, Operador |
| PUT .../activar | Administrador |
| PUT .../desactivar | Administrador |
| GET .../historial | Administrador, Usuario, Operador |
| GET .../verificar-rut | Administrador, Operador |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| ChileProveedor | Verificación de datos del proveedor por RUT |
| Mercado Público | Sincronización de órdenes de compra |

### Eventos

| Evento | Disparador |
|--------|------------|
| ProveedorCreado | POST exitoso |
| ProveedorActualizado | PUT exitoso |
| ProveedorActivado | PUT /activar exitoso |
| ProveedorDesactivado | PUT /desactivar exitoso |

---

## 11. DocDigital (Gobierno Digital)

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/docdigital/bandeja` | Documentos pendientes desde DocDigital |
| POST | `/api/docdigital/registrar` | Registrar documento DocDigital en DocFlow |
| POST | `/api/docdigital/enviar` | Enviar documento DocFlow → DocDigital |
| GET | `/api/docdigital/documentos` | Listar documentos DocDigital registrados |
| GET | `/api/docdigital/documentos/{id:guid}` | Obtener tracking de documento DocDigital |
| POST | `/api/docdigital/documentos/{id:guid}/descargar-pdf` | Descargar PDF desde DocDigital |

### GET /api/docdigital/bandeja

**Response `200 OK`:**
```json
{
  "items": [
    {
      "idExterno": "DD-2026-12345",
      "remitente": "Gobierno Regional",
      "materia": "Solicitud de informe",
      "fechaEmision": "2026-04-01",
      "estadoTracking": "Pendiente",
      "tienePDF": true
    }
  ],
  "fuente": "cache | api_directa",
  "ultimaSincronizacion": "2026-04-01T10:00:00Z"
}
```

### POST /api/docdigital/registrar

**Request Body:**
```json
{
  "idExterno": "DD-2026-12345 (obligatorio)",
  "derivarAId": "guid (opcional, deriva automáticamente tras registro)"
}
```

**Response `201 Created`:**
```json
{
  "documentoId": "guid",
  "correlativo": 1520,
  "cite": "DocDigital:DD-2026-12345",
  "estado": "Pendiente"
}
```

**Response `409 Conflict`:** Documento DocDigital ya registrado.

### POST /api/docdigital/enviar

**Request Body:**
```json
{
  "documentoId": "guid (obligatorio)",
  "destinatarioExterno": "Organismo Receptor",
  "comuna": "string (opcional)",
  "materia": "string (opcional)"
}
```

**Response `200 OK`:**
```json
{
  "ticketId": "DD-OUT-98765",
  "estadoTracking": "Pendiente",
  "fechaEnvio": "2026-04-01T10:00:00Z"
}
```

**Response `400 Bad Request`:** Documento no está firmado.

### GET /api/docdigital/documentos/{id}/descargar-pdf

**Response `200 OK`:** Binary PDF file.

### Validaciones

- **Registrar:** idExterno único. No duplicados. Si el documento ya fue registrado, error 409.
- **Enviar:** solo documentos en estado `Firmado` pueden ser enviados a DocDigital.
- La bandeja se obtiene de caché local (actualizada por polling). Si no hay caché, llama a API DocDigital directamente.
- Timeout API DocDigital: 30s configurable.

### Transiciones de Estado (Tracking DocDigital)

```
Pendiente → [Entregar] → Entregado → [Leer] → Lectura → [Archivar] → Archivado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/docdigital/bandeja | Administrador, Usuario, Operador |
| POST /api/docdigital/registrar | Administrador, Operador |
| POST /api/docdigital/enviar | Administrador, Operador |
| GET /api/docdigital/documentos | Administrador, Usuario, Operador |
| GET .../documentos/{id} | Administrador, Usuario, Operador |
| POST .../descargar-pdf | Administrador, Usuario, Operador |

### Integraciones

| Servicio | Autenticación | Endpoint |
|----------|--------------|----------|
| DocDigital API | OAuth2 Client Credentials | `https://api.doc.digital.gob.cl` |
| Polling | Intervalo: 15 min (configurable) | |

### Eventos

| Evento | Disparador |
|--------|------------|
| DocumentoDocDigitalRegistrado | POST /registrar exitoso |
| DocumentoEnviadoDocDigital | POST /enviar exitoso |
| TrackingActualizado | Polling detecta cambio de estado en DocDigital |
| ErrorConexionDocDigital | Fallo de autenticación o timeout |

---

## 12. Email Corporativo

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/email/configuracion` | Obtener configuración IMAP/SMTP |
| PUT | `/api/email/configuracion` | Actualizar configuración de cuentas |
| POST | `/api/email/configuracion/probar` | Probar conexión IMAP |
| GET | `/api/email/historial-polling` | Historial de ejecuciones de polling |
| GET | `/api/email/bandeja` | Documentos generados desde email |
| POST | `/api/email/reenviar` | Reenviar email desde DocFlow |
| POST | `/api/email/responder` | Responder email con plantilla |

### PUT /api/email/configuracion

**Request Body:**
```json
{
  "cuentas": [
    {
      "email": "notificaciones@municipalidad.cl",
      "protocoloLectura": "IMAP",
      "hostLectura": "imap.gmail.com",
      "puertoLectura": 993,
      "usuarioLectura": "notificaciones@municipalidad.cl",
      "passwordLectura": "encrypted",
      "usarSSL": true,
      "hostEnvio": "smtp.gmail.com",
      "puertoEnvio": 587,
      "usuarioEnvio": "notificaciones@municipalidad.cl",
      "passwordEnvio": "encrypted",
      "intervaloPollingMinutos": 15,
      "reglas": [
        {
          "nombre": "Facturas SII",
          "condiciones": {
            "remitenteDominio": "@sii.cl",
            "asuntoContiene": "Factura",
            "tipoAdjunto": ".xml"
          },
          "accion": {
            "crearDocumentoTipo": "DTE",
            "subBandeja": "facturas"
          }
        }
      ],
      "activa": true
    }
  ]
}
```

### POST /api/email/configuracion/probar

**Request Body:**
```json
{
  "cuentaEmail": "notificaciones@municipalidad.cl"
}
```

**Response `200 OK`:**
```json
{
  "conexionIMAP": true,
  "conexionSMTP": true,
  "mensaje": "Conexión exitosa. 25 emails no leídos en bandeja."
}
```

### GET /api/email/historial-polling

**Response `200 OK`:**
```json
{
  "ejecuciones": [
    {
      "fecha": "2026-04-01T10:00:00Z",
      "cuenta": "notificaciones@municipalidad.cl",
      "emailsRecibidos": 5,
      "emailsClasificados": 3,
      "documentosCreados": 3,
      "errores": 0,
      "duracionMs": 4500
    }
  ],
  "ultimaEjecucion": "2026-04-01T10:15:00Z"
}
```

### Validaciones

- Configuración: host, puerto, usuario, password obligatorios.
- Al probar conexión, se valida IMAP (lectura) y SMTP (envío).
- Password almacenada cifrada (AES-256).
- Reglas de clasificación: al menos una condición por regla.
- Si un email no coincide con ninguna regla, se clasifica como `Sin Clasificar`.

### Transiciones de Estado

```
Email → [Polling] → Clasificado → [Crear Documento] → Documento Pendiente
Email → [Polling] → Sin Clasificar → [Bandeja Email]
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/email/configuracion | Administrador |
| PUT /api/email/configuracion | Administrador |
| POST .../configuracion/probar | Administrador |
| GET .../historial-polling | Administrador |
| GET .../bandeja | Administrador, Usuario, Operador |
| POST .../reenviar | Administrador, Usuario, Operador |
| POST .../responder | Administrador, Usuario, Operador |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| IMAP (Gmail, Office 365) | Lectura automática de correos |
| SMTP | Envío de notificaciones y respuestas |
| Polling automático | Hosted Service: EmailPollingService |

### Eventos

| Evento | Disparador |
|--------|------------|
| EmailRecibido | Polling detecta nuevo email |
| DocumentoDesdeEmailCreado | Email convertido a documento DocFlow |
| ErrorConexionEmail | Fallo de conexión IMAP/SMTP |
| EmailRespondido | POST /responder exitoso |

---

## 13. Facturas DTE

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/facturas` | Listar facturas (con filtros por sub-bandeja) |
| GET | `/api/facturas/{id:guid}` | Obtener detalle de factura DTE |
| POST | `/api/facturas/{id:guid}/validar` | Validar timbre electrónico SII |
| POST | `/api/facturas/{id:guid}/aprobar` | Aprobar factura |
| POST | `/api/facturas/{id:guid}/rechazar` | Rechazar factura |
| POST | `/api/facturas/{id:guid}/pagar` | Registrar pago |
| POST | `/api/facturas/{id:guid}/vincular` | Vincular a expediente/contrato |
| GET | `/api/facturas/libro-compras` | Exportar libro de compras |

### GET /api/facturas

**Query Parameters:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| subBandeja | string | `pendientes`, `aprobadas`, `pagadas`, `rechazadas` |
| formatoDte | string | 33, 34, 56, 61, 52 |
| proveedorId | guid | | |
| fechaDesde | date | | |
| fechaHasta | date | | |
| estado | string | | |
| pagina | int | Default: 1 |
| tamanoPagina | int | Default: 50 |

**Response `200 OK`:**
```json
{
  "items": [
    {
      "id": "guid",
      "formatoDte": 33,
      "folio": "123456",
      "rutProveedor": "76.123.456-7",
      "razonSocialProveedor": "Proveedor ABC SpA",
      "montoNeto": 1000000,
      "montoIva": 190000,
      "montoTotal": 1190000,
      "fechaEmision": "2026-03-28",
      "fechaRecepcionDocFlow": "2026-04-01T10:00:00Z",
      "estado": "PendienteRevision",
      "timbreValido": true,
      "expedienteVinculado": { "id": "guid", "nombre": "Contrato 2026-001" },
      "ocMercadoPublico": "OC-12345"
    }
  ],
  "totalItems": 45,
  "totalPendientes": 12,
  "totalAprobadas": 20,
  "totalPagadas": 10,
  "totalRechazadas": 3
}
```

### POST /api/facturas/{id}/validar

**Response `200 OK`:**
```json
{
  "timbreValido": true,
  "rutProveedorCoincide": true,
  "montoCoincideOC": true,
  "detalleValidacion": {
    "timbre": "OK - Firma SII válida",
    "rutEmisor": "76.123.456-7",
    "fechaEmision": "2026-03-28",
    "montoTotal": 1190000
  }
}
```

### POST /api/facturas/{id}/pagar

**Request Body:**
```json
{
  "fechaPago": "2026-04-15",
  "montoPagado": 1190000,
  "comprobantePago": "TRX-2026-0042",
  "medioPago": "transferencia | cheque | efectivo"
}
```

### POST /api/facturas/{id}/vincular

**Request Body:**
```json
{
  "expedienteId": "guid",
  "tipoVinculo": "Contrato | OrdenCompra | Expediente"
}
```

### Validaciones

- **Validar:** integridad del timbre electrónico SII (firma del XML). RUT proveedor vs ChileProveedor opcional.
- **Aprobar:** solo si estado == `PendienteRevision` y validación pasó.
- **Rechazar:** requiere `motivo` obligatorio.
- **Pagar:** solo si estado == `Aprobado`. No se puede pagar dos veces.
- Monto pagado no puede exceder monto total de la factura.
- Folio + RUT proveedor: combinación única en el sistema.

### Transiciones de Estado

```
[SII Polling] → Recibido → [Validar] → PendienteRevision → [Aprobar] → Aprobado → [Pagar] → Pagado
                                                         → [Rechazar] → Rechazado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/facturas | Administrador, Usuario, Operador |
| GET /api/facturas/{id} | Administrador, Usuario, Operador |
| POST /api/facturas | Administrador, Operador (carga manual) |
| POST .../validar | Administrador, Operador |
| POST .../aprobar | Administrador, Aprobador (según workflow) |
| POST .../rechazar | Administrador, Aprobador |
| POST .../pagar | Administrador, Tesorería |
| POST .../vincular | Administrador, Usuario, Operador |
| GET .../libro-compras | Administrador, Contabilidad |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| SII | Recepción automática de DTE vía polling |
| ChileProveedor | Verificación de RUT proveedor |
| Mercado Público | Validación contra OC |
| Polling SII | SIIPollingService (Hosted Service) |

### Eventos

| Evento | Disparador |
|--------|------------|
| FacturaRecibida | Polling SII descarga nuevo DTE |
| FacturaValidada | POST /validar exitoso |
| FacturaAprobada | POST /aprobar exitoso |
| FacturaRechazada | POST /rechazar exitoso |
| FacturaPagada | POST /pagar exitoso |
| NotificacionNuevaFactura | Al recibir nueva factura (in-app + email) |

---

## 14. Seguridad y Autenticación

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/auth/login` | Iniciar sesión (local) |
| POST | `/api/auth/logout` | Cerrar sesión |
| POST | `/api/auth/refresh` | Refrescar token |
| GET | `/api/auth/me` | Obtener usuario autenticado |
| GET | `/api/auth/claveunica` | Redirigir a ClaveÚnica OIDC |
| GET | `/api/auth/claveunica/callback` | Callback OIDC ClaveÚnica |
| POST | `/api/auth/mfa/enable` | Habilitar MFA TOTP |
| POST | `/api/auth/mfa/verify` | Verificar código TOTP |
| POST | `/api/auth/mfa/disable` | Deshabilitar MFA |
| GET | `/api/usuarios` | Listar usuarios |
| GET | `/api/usuarios/{id:guid}` | Obtener usuario |
| POST | `/api/usuarios` | Crear usuario (admin) |
| PUT | `/api/usuarios/{id:guid}` | Actualizar usuario |
| PUT | `/api/usuarios/{id:guid}/bloquear` | Bloquear/desbloquear usuario |
| GET | `/api/roles` | Listar roles |
| POST | `/api/roles` | Crear rol |
| PUT | `/api/roles/{id:guid}` | Actualizar rol |
| GET | `/api/departamentos` | Listar departamentos |
| GET | `/api/formatos-documento` | Listar formatos de documento |
| GET | `/api/estados` | Listar estados disponibles |
| GET | `/api/categorias` | Listar categorías |

### POST /api/auth/login

**Request Body:**
```json
{
  "username": "string (obligatorio)",
  "password": "string (obligatorio)",
  "mfaCode": "string (opcional, si MFA habilitado)"
}
```

**Response `200 OK`:**
```json
{
  "accessToken": "jwt...",
  "expiresIn": 900,
  "refreshToken": "guid",
  "usuario": {
    "id": "guid",
    "username": "jperez",
    "nombre": "Juan Pérez",
    "email": "jperez@municipalidad.cl",
    "roles": ["Usuario"],
    "departamento": { "id": "guid", "nombre": "Legal" },
    "mfaHabilitado": true,
    "permisos": {
      "bandeja": true,
      "crearDocumento": true,
      "derivar": true,
      "firmar": false,
      "admin": false,
      "reportes": "ver"
    }
  }
}
```

**Response `401 Unauthorized`:**
```json
{
  "error": "Credenciales inválidas",
  "intentosRestantes": 3
}
```

### POST /api/auth/refresh

**Request Body:**
```json
{
  "refreshToken": "guid"
}
```

**Response `200 OK`:**
```json
{
  "accessToken": "jwt...",
  "expiresIn": 900,
  "refreshToken": "guid (nuevo, con rotación)"
}
```

### POST /api/auth/mfa/enable

**Response `200 OK`:**
```json
{
  "secret": "JBSWY3DPEHPK3PXP",
  "qrCodeUrl": "otpauth://totp/DocFlow:jperez?secret=...&issuer=DocFlow"
}
```

### POST /api/auth/mfa/verify

**Request Body:**
```json
{
  "code": "123456"
}
```

**Response `200 OK`:**
```json
{
  "habilitado": true
}
```

### Validaciones

- **Login:** username + password obligatorios. Si MFA habilitado, `mfaCode` obligatorio.
- **Password policy:** mínimo 8 caracteres, 1 mayúscula, 1 minúscula, 1 número.
- **Bloqueo:** 5 intentos fallidos → cuenta bloqueada por 30 minutos.
- **Refresh token:** rotación (cada refresh invalida el anterior). Max 5 tokens activos por usuario.
- **JWT:** expira en 15 min (access), refresh token expira en 7 días.
- Misma política para ClaveÚnica: si el usuario existe y tiene MFA, se solicita después del callback OIDC.

### Transiciones de Estado

```
[Login intento] → [válido] → Autenticado (JWT emitido)
                → [inválido < 5] → Contador intentos++
                → [inválido = 5] → Cuenta Bloqueada (30 min)
[Refresh] → Nuevo access token + nuevo refresh token (viejo invalidado)
[Logout] → Refresh token invalidado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST /api/auth/login | Público (sin auth) |
| POST /api/auth/claveunica | Público |
| GET /api/auth/claveunica/callback | Público |
| POST /api/auth/refresh | Público (con refresh token) |
| POST /api/auth/logout | Todos los autenticados |
| GET /api/auth/me | Todos los autenticados |
| POST /api/auth/mfa/* | Todos los autenticados |
| GET /api/usuarios | Administrador |
| POST /api/usuarios | Administrador |
| PUT /api/usuarios/{id} | Administrador |
| PUT .../bloquear | Administrador |
| GET /api/roles | Administrador |
| POST /api/roles | Administrador |
| PUT /api/roles/{id} | Administrador |
| GET /api/departamentos | Todos los autenticados |
| GET /api/formatos-documento | Todos los autenticados |
| GET /api/estados | Todos los autenticados |
| GET /api/categorias | Todos los autenticados |

### Integraciones

| Servicio | Protocolo | Propósito |
|----------|-----------|-----------|
| ClaveÚnica | OIDC (Authorization Code + PKCE) | Autenticación con identidad del gobierno |
| FirmaGob | JWT | Firma electrónica (no directa en auth) |

### Eventos

| Evento | Disparador |
|--------|------------|
| UsuarioAutenticado | Login exitoso |
| UsuarioBloqueado | 5 intentos fallidos |
| MFAActivado | POST /mfa/verify exitoso |
| SesionCerrada | POST /logout |
| RefreshTokenRotado | POST /refresh |

---

## 15. OIRS (Oficina de Información, Reclamos y Sugerencias)

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/oirs` | Listar solicitudes OIRS |
| POST | `/api/oirs` | Crear solicitud (desde portal o intranet) |
| GET | `/api/oirs/{id:guid}` | Obtener detalle de solicitud |
| PUT | `/api/oirs/{id:guid}` | Actualizar solicitud (cambio de estado, datos) |
| POST | `/api/oirs/{id:guid}/derivar` | Derivar a departamento |
| GET | `/api/oirs/{id:guid}/trazabilidad` | Trazabilidad completa de la solicitud |
| POST | `/api/oirs/{id:guid}/responder` | Registrar respuesta oficial |
| POST | `/api/oirs/{id:guid}/solicitar-info` | Solicitar información adicional al ciudadano |
| GET | `/api/oirs/oficina/bandeja` | Bandeja de gestión interna OIRS |
| POST | `/api/oirs/{id:guid}/derivar-interno` | Derivar a otro funcionario interno |
| GET | `/api/oirs/indicadores` | Dashboard de indicadores OIRS |
| GET | `/api/oirs/{id:guid}/historial-respuestas` | Historial de respuestas |
| GET | `/api/oirs/codigo/{codigo}` | Seguimiento público por código |

### POST /api/oirs

**Request Body:**
```json
{
  "nombreSolicitante": "string (obligatorio)",
  "emailSolicitante": "string (obligatorio si notificación por email)",
  "telefonoSolicitante": "string (opcional)",
  "tipoSolicitud": "reclamo | sugerencia | consulta | solicitud_informacion",
  "materia": "string (obligatorio)",
  "descripcion": "string (obligatorio)",
  "departamentoId": "guid (opcional, auto-clasificación si no se provee)",
  "adjuntos": ["file (multipart, opcional)"],
  "origen": "portal | presencial | intranet"
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "codigoSeguimiento": "OIRS-2026-0042",
  "estado": "Recibido",
  "fechaIngreso": "2026-04-01T10:00:00Z",
  "fechaLimite": "2026-04-29T10:00:00Z",
  "diasHabilesRestantes": 20
}
```

### POST /api/oirs/{id}/responder

**Request Body:**
```json
{
  "respuesta": "string (obligatorio)",
  "documentoRespuestaId": "guid (opcional, documento PDF generado)",
  "notificarCiudadano": true,
  "cerrarSolicitud": false
}
```

### GET /api/oirs/indicadores

**Response `200 OK`:**
```json
{
  "total": 150,
  "pendientes": 30,
  "enProceso": 45,
  "respondidas": 60,
  "cerradas": 15,
  "tiempoPromedioRespuestaHoras": 72,
  "alertasPlazo": 5,
  "vencidas": 2
}
```

### Validaciones

- Campos obligatorios: `nombreSolicitante`, `tipoSolicitud`, `materia`, `descripcion`.
- Email: formato válido si se provee.
- Plazo legal: 20 días hábiles (DECRETO 968). Cálculo automático al crear.
- No se puede cerrar una solicitud sin respuesta registrada.
- Respuesta: `cerrarSolicitud = true` solo si hay respuesta completa.
- Derivación: requiere `departamentoDestinoId` o `funcionarioDestinoId`.
- Código de seguimiento: formato `OIRS-{año}-{correlativo}`, único.

### Transiciones de Estado

```
Portal → [Crear] → Recibido → [Derivar] → En Proceso → [Responder] → Respondido → [Cerrar] → Cerrado
                                                          → [Solicitar Info] → PendienteRespuesta ← [Recibir Info]
En Proceso → [Reabrir] → Recibido (si respuestainsuficiente)
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/oirs | Administrador, Usuario, Operador (OIRS) |
| POST /api/oirs | Público (portal), Administrador, Operador |
| GET /api/oirs/{id} | Administrador, Usuario, Operador (OIRS) |
| PUT /api/oirs/{id} | Administrador, Operador (OIRS) |
| POST .../derivar | Administrador, Operador (OIRS) |
| GET .../trazabilidad | Administrador, Usuario, Operador (OIRS) |
| POST .../responder | Administrador, Operador (OIRS) |
| POST .../solicitar-info | Administrador, Operador (OIRS) |
| GET .../oficina/bandeja | Administrador, Usuario, Operador (OIRS) |
| POST .../derivar-interno | Administrador, Usuario, Operador (OIRS) |
| GET .../indicadores | Administrador |
| GET /api/oirs/codigo/{codigo} | Público |
| GET .../historial-respuestas | Administrador, Usuario, Operador (OIRS) |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| Email (SMTP) | Notificación al ciudadano (reclamo recibido, respuesta, alerta) |
| SMS | Notificación alternativa al ciudadano |
| Sistema | Notificación in-app al funcionario asignado |

### Eventos

| Evento | Disparador |
|--------|------------|
| OIRSCreado | POST /oirs exitoso (notificar ciudadano) |
| OIRSDerivado | POST /derivar exitoso (notificar depto destino) |
| OIRSRespondido | POST /responder exitoso (notificar ciudadano) |
| OIRSCerrado | PUT con estado=Cerrado |
| OIRSAlertaPlazo | Automático cuando restan < 5 días hábiles |
| OIRSInfoSolicitada | POST /solicitar-info exitoso |

---

## 16. Portal Ciudadano

### Endpoints

Todos los endpoints públicos (sin auth) o con auth ClaveÚnica.

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/portal/tramites` | Consultar trámites públicos |
| GET | `/api/portal/tramites/{id:guid}` | Detalle de trámite |
| POST | `/api/portal/oirs` | Enviar reclamo desde portal |
| GET | `/api/portal/oirs/{codigo}` | Seguimiento de reclamo por código |
| GET | `/api/portal/noticias` | Listar noticias/avisos públicos |
| GET | `/api/portal/noticias/{id:guid}` | Detalle de noticia |
| GET | `/api/portal/calendario` | Eventos municipales |
| GET | `/api/portal/mapa` | Servicios municipales georreferenciados |
| GET | `/api/portal/encuestas` | Encuestas activas |
| POST | `/api/portal/encuestas` | Responder encuesta |
| GET | `/api/portal/encuestas/{id:guid}/resultados` | Resultados de encuesta |
| POST | `/api/portal/correspondencia` | Enviar email al municipio |
| POST | `/api/portal/facturas` | Ingresar factura de proveedor |
| GET | `/api/portal/facturas/{id:guid}/seguimiento` | Tracking de pago de factura |
| GET | `/api/portal/verificacion-qr/{codigo}` | Verificar autenticidad de documento vía QR |
| GET | `/api/admin/portal/contenido` | Admin: listar contenido del portal |
| PUT | `/api/admin/portal/contenido/{id:guid}` | Admin: actualizar contenido |
| POST | `/api/admin/portal/contenido` | Admin: crear contenido |
| DELETE | `/api/admin/portal/contenido/{id:guid}` | Admin: eliminar contenido |

### GET /api/portal/tramites

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| codigo | string | Buscar por código de trámite |
| rut | string | Buscar por RUT |
| tipo | string | Filtrar por tipo de trámite |

**Response `200 OK`:**
```json
{
  "items": [
    {
      "codigo": "T-2026-0042",
      "tipo": "Certificado de Residencia",
      "estado": "En Proceso",
      "fechaIngreso": "2026-03-28",
      "departamento": "OIRS"
    }
  ]
}
```

### GET /api/portal/noticias

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| pagina | int | Default: 1 |
| tamanoPagina | int | Default: 20 |
| categoria | string | Opcional |

### GET /api/portal/calendario

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| mes | int | Mes (1-12) |
| anio | int | Año |

### GET /api/portal/mapa

**Response `200 OK`:**
```json
{
  "servicios": [
    {
      "id": "guid",
      "nombre": "Biblioteca Municipal",
      "direccion": "Calle Principal 123",
      "latitud": -33.456,
      "longitud": -70.648,
      "horario": "Lun-Vie 9:00-18:00",
      "telefono": "+56 2 1234 5678",
      "categoria": "Cultura"
    }
  ]
}
```

### POST /api/portal/oirs

**Request Body:**
```json
{
  "nombreSolicitante": "string",
  "emailSolicitante": "string",
  "telefonoSolicitante": "string (opcional)",
  "tipoSolicitud": "reclamo | sugerencia | consulta",
  "materia": "string",
  "descripcion": "string",
  "adjuntos": ["file (multipart)"]
}
```

**Response `201 Created`:**
```json
{
  "codigoSeguimiento": "OIRS-2026-0042",
  "estado": "Recibido"
}
```

### POST /api/portal/facturas

**Request Body:**
```json
{
  "rutProveedor": "76.123.456-7",
  "razonSocial": "Proveedor ABC SpA",
  "email": "contacto@proveedor.cl",
  "formatoDte": 33,
  "folio": "123456",
  "montoTotal": 1190000,
  "xmlDte": "base64 (archivo XML del DTE)",
  "pdfDte": "base64 (opcional, PDF del DTE)"
}
```

### GET /api/portal/facturas/{id}/seguimiento

**Response `200 OK`:**
```json
{
  "folio": "123456",
  "montoTotal": 1190000,
  "estado": "PendienteRevision | Aprobado | Pagado | Rechazado",
  "fechaIngreso": "2026-04-01T10:00:00Z",
  "fechaAprobacion": null,
  "fechaPago": null
}
```

### GET /api/portal/verificacion-qr/{codigo}

**Response `200 OK`:**
```json
{
  "valido": true,
  "documento": {
    "correlativo": 1042,
    "formato": "OFI",
    "numero": "2026-0042",
    "materia": "Solicitud de certificado",
    "fechaEmision": "2026-03-28",
    "estado": "Firmado",
    "firmadoPor": "Juan Pérez (FirmaGob)",
    "fechaFirma": "2026-03-28T15:00:00Z"
  }
}
```

### PUT /api/admin/portal/contenido/{id}

**Request Body:**
```json
{
  "tipo": "noticia | aviso | evento | tramite | servicio_mapa",
  "titulo": "string",
  "contenido": "string (HTML o markdown)",
  "imagenUrl": "string (opcional)",
  "fechaPublicacion": "date",
  "fechaExpiracion": "date (opcional)",
  "activo": true,
  "categoria": "string (opcional)",
  "metadata": {}
}
```

### Validaciones

- **Portal público:** endpoints sin autenticación (excepto admin).
- **QR:** código único por documento, generado al firmar.
- **Encuestas:** solo se puede responder una vez por IP/RUT.
- **Facturas proveedor:** XML DTE obligatorio. Validación de timbre al ingresar.
- **Correspondencia:** captcha obligatorio para evitar spam.
- **Contenido admin:** solo accesible desde intranet (CORS + IP whitelist).

### Transiciones de Estado

- Las solicitudes OIRS creadas desde portal ingresan con estado `Recibido` (módulo 15).
- Las facturas ingresadas desde portal siguen el mismo workflow DTE (módulo 13).

### Permisos

| Endpoint | Roles |
|----------|-------|
| GET /api/portal/tramites | Público |
| GET /api/portal/tramites/{id} | Público |
| POST /api/portal/oirs | Público |
| GET /api/portal/oirs/{codigo} | Público |
| GET /api/portal/noticias | Público |
| GET /api/portal/calendario | Público |
| GET /api/portal/mapa | Público |
| GET /api/portal/encuestas | Público |
| POST /api/portal/encuestas | Público |
| POST /api/portal/correspondencia | Público |
| POST /api/portal/facturas | Público |
| GET /api/portal/facturas/{id}/seguimiento | Público |
| GET /api/portal/verificacion-qr/{codigo} | Público |
| GET /api/admin/portal/contenido | Administrador |
| PUT /api/admin/portal/contenido/{id} | Administrador |
| POST /api/admin/portal/contenido | Administrador |
| DELETE /api/admin/portal/contenido/{id} | Administrador |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| ClaveÚnica | Autenticación de ciudadanos en portal |
| QR Code | Generación y validación de códigos QR |
| Mapa (Google Maps / Leaflet) | Georreferenciación de servicios |
| Push notifications | Notificaciones a app móvil |

### Eventos

| Evento | Disparador |
|--------|------------|
| OIRSPortalCreado | POST /portal/oirs exitoso |
| FacturaPortalIngresada | POST /portal/facturas exitoso |
| CorrespondenciaEnviada | POST /portal/correspondencia exitoso |
| EncuestaRespondida | POST /portal/encuestas exitoso |
| QRVerificado | GET /portal/verificacion-qr/{codigo} |

---

## 17. RRHH (Recursos Humanos)

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/rrhh/permisos` | Solicitar permiso/vacaciones |
| GET | `/api/rrhh/permisos` | Historial de permisos |
| GET | `/api/rrhh/permisos/disponibilidad` | Días/horas disponibles por tipo |
| PUT | `/api/rrhh/permisos/{id:guid}/aprobar` | Aprobar permiso |
| PUT | `/api/rrhh/permisos/{id:guid}/rechazar` | Rechazar permiso |
| POST | `/api/rrhh/horas-extras` | Solicitar horas extras |
| GET | `/api/rrhh/horas-extras` | Historial horas extras |
| POST | `/api/rrhh/horas-extras/validar-mensual` | Validación mensual vs reloj control |
| GET | `/api/rrhh/horas-extras/memo-mensual` | Memo mensual consolidado |
| PUT | `/api/rrhh/horas-extras/{id:guid}/aprobar` | Aprobar horas extras |
| PUT | `/api/rrhh/horas-extras/{id:guid}/rechazar` | Rechazar horas extras |
| POST | `/api/rrhh/licencias` | Registrar licencia de salud |
| GET | `/api/rrhh/licencias` | Historial licencias |
| PUT | `/api/rrhh/licencias/{id:guid}/aprobar` | Aprobar licencia |
| PUT | `/api/rrhh/licencias/{id:guid}/rechazar` | Rechazar licencia |
| POST | `/api/rrhh/liquidaciones` | Cargar liquidación de sueldo |
| GET | `/api/rrhh/liquidaciones` | Listar liquidaciones |
| GET | `/api/rrhh/liquidaciones/{id:guid}` | Obtener liquidación PDF |
| POST | `/api/rrhh/liquidaciones/firmar-masivo` | Firma masiva de liquidaciones |
| GET | `/api/rrhh/liquidaciones/mis-liquidaciones` | Liquidaciones del funcionario actual |

### POST /api/rrhh/permisos

**Request Body:**
```json
{
  "tipo": "vacaciones | administrativo | matrimonio | nacimiento | defuncion_conyuge | defuncion_hijo | defuncion_pariente | sindical",
  "fechaInicio": "2026-05-01",
  "fechaTermino": "2026-05-15",
  "diasSolicitados": 15,
  "motivo": "string (opcional)",
  "adjuntos": ["file (multipart, opcional)"]
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "tipo": "vacaciones",
  "estado": "Pendiente",
  "diasDisponiblesRestantes": 10,
  "diasSolicitados": 15,
  "fechaInicio": "2026-05-01",
  "fechaTermino": "2026-05-15"
}
```

### GET /api/rrhh/permisos/disponibilidad

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| usuarioId | guid | Opcional (default: usuario autenticado) |
| tipo | string | Opcional (filtrar por tipo de permiso) |

**Response `200 OK`:**
```json
{
  "vacaciones": { "totalAnual": 15, "usados": 5, "disponibles": 10 },
  "administrativo": { "totalAnual": 5, "usados": 2, "disponibles": 3 },
  "horasExtras": { "limiteMensualHoras": 40, "usadasEsteMes": 12, "disponibles": 28 }
}
```

### POST /api/rrhh/horas-extras

**Request Body:**
```json
{
  "fecha": "2026-04-01",
  "horaInicio": "18:00",
  "horaTermino": "20:30",
  "cantidadHoras": 2.5,
  "motivo": "string (obligatorio)",
  "modalidad": "compensacion | pago"
}
```

### POST /api/rrhh/horas-extras/validar-mensual

**Request Body:**
```json
{
  "mes": 4,
  "anio": 2026
}
```

**Response `200 OK`:**
```json
{
  "validacion": [
    {
      "funcionarioId": "guid",
      "nombre": "Juan Pérez",
      "horasSolicitadas": 10,
      "horasRegistradasReloj": 9.5,
      "horasAprobadas": 9.5,
      "discrepancia": "0.5 hora sin registro en relojcontrol.com",
      "estado": "parcial"
    }
  ]
}
```

### POST /api/rrhh/licencias

**Request Body:**
```json
{
  "fechaInicio": "2026-04-01",
  "fechaTermino": "2026-04-15",
  "tipoLicencia": "reposo | prenatal | postnatal | enfermedad_hijo",
  "folio": "L-2026-12345",
  "archivo": "file (multipart, PDF/JPG/PNG)"
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "estado": "Cargada",
  "folio": "L-2026-12345",
  "fechaInicio": "2026-04-01",
  "fechaTermino": "2026-04-15"
}
```

### POST /api/rrhh/liquidaciones

**Request:** `multipart/form-data` (individual) o `POST` con array (masivo SMC).

**Request Body (masivo desde SMC):**
```json
{
  "mes": 3,
  "anio": 2026,
  "archivoSMC": "file (multipart, .csv o .xlsx)",
  "funcionarios": [
    {
      "rut": "12.345.678-9",
      "montoImponible": 1500000,
      "montoLiquido": 1200000,
      "descuentos": { "afp": 150000, "salud": 75000, "impuesto": 75000 }
    }
  ]
}
```

### POST /api/rrhh/liquidaciones/firmar-masivo

**Request Body:**
```json
{
  "periodo": { "mes": 3, "anio": 2026 },
  "liquidacionIds": ["guid"]
}
```

### Validaciones

- **Permisos:** fechaInicio <= fechaTermino. Validar disponibilidad de días antes de crear.
- **Vacaciones:** no se pueden solicitar más días que los disponibles.
- **Horas extras:** cantidadHoras > 0. Validar que no exceda límite mensual (40h).
- **Licencias:** folio único. Archivo obligatorio (PDF, JPG, PNG).
- **Liquidaciones:** mes + año deben ser anteriores al actual. Carga masiva valida RUT de cada funcionario.
- Aprobación de permisos: secuencia de roles según tipo (jefatura → RRHH → director).
- Decreto automático: al aprobar ciertos tipos, se genera documento DocFlow automáticamente.

### Transiciones de Estado

```
Permisos:
  [Solicitar] → Pendiente → [Aprobar] → Aprobado → [Generar Decreto] → Decretado
                          → [Rechazar] → Rechazado

Horas Extras:
  [Solicitar] → Pendiente → [Aprobar Jefatura] → Aprobado Jefatura → [Validar RRHH] → Validado
                          → [Rechazar] → Rechazado

Licencias:
  [Registrar] → Cargada → [Revisar RRHH] → En Revisión → [Aprobar] → Aprobada → [Generar Decreto] → Decretada
                                                      → [Rechazar] → Rechazada

Liquidaciones:
  [Cargar] → PendienteFirma → [Firmar Individual/Masivo] → Firmada → [Publicar] → Publicada
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST /api/rrhh/permisos | Administrador, Usuario, Operador (todos los funcionarios) |
| GET /api/rrhh/permisos | Administrador, Usuario, Operador (propios + RRHH ve todos) |
| GET .../disponibilidad | Administrador, Usuario, Operador |
| PUT .../permisos/{id}/aprobar | Administrador, Jefatura, RRHH |
| PUT .../permisos/{id}/rechazar | Administrador, Jefatura, RRHH |
| POST .../horas-extras | Administrador, Usuario, Operador |
| POST .../validar-mensual | Administrador, RRHH |
| GET .../memo-mensual | Administrador, RRHH |
| PUT .../horas-extras/{id}/aprobar | Administrador, Jefatura |
| POST .../licencias | Administrador, Usuario, Operador |
| GET .../licencias | Administrador, Usuario (propias), RRHH (todas) |
| PUT .../licencias/{id}/aprobar | Administrador, RRHH |
| POST .../liquidaciones | Administrador, RRHH |
| GET .../liquidaciones | Administrador, RRHH, Usuario (propias) |
| GET .../liquidaciones/mis-liquidaciones | Usuario autenticado |
| POST .../firmar-masivo | Administrador, Firmante (Director/Alcalde) |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| relojcontrol.com | Validación mensual de horas extras contra sistema de asistencia |
| DocFlow | Generación automática de decretos, memos, documentos oficiales |
| FirmaGob | Firma electrónica individual o masiva de liquidaciones y decretos |
| SMC | Carga masiva de liquidaciones desde archivos SMC |

### Eventos

| Evento | Disparador |
|--------|------------|
| PermisoSolicitado | POST /permisos |
| PermisoAprobado | PUT /permisos/{id}/aprobar |
| PermisoRechazado | PUT /permisos/{id}/rechazar |
| HorasExtraSolicitadas | POST /horas-extras |
| HorasExtraAprobadas | PUT /horas-extras/{id}/aprobar |
| LicenciaRegistrada | POST /licencias |
| LicenciaAprobada | PUT /licencias/{id}/aprobar |
| LiquidacionCargada | POST /liquidaciones |
| LiquidacionFirmada | POST /firmar-masivo exitoso |
| DecretoGenerado | Automático al aprobar permiso/licencia |

---

## 18. Firma Electrónica

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/firmas/tickets` | Enviar documento a FirmaGob para firma |
| GET | `/api/firmas/tickets/{id:guid}` | Consultar estado de ticket de firma |
| POST | `/api/firmas/tickets/{id:guid}/validate` | Validar documento firmado |
| GET | `/api/firmas/historial` | Historial de firmas |
| GET | `/api/firmas/configuracion` | Obtener configuración FirmaGob |
| PUT | `/api/firmas/configuracion` | Actualizar configuración |

### POST /api/firmas/tickets

**Request Body:**
```json
{
  "documentoId": "guid (obligatorio)",
  "firmanteRun": "12345678-9 (obligatorio, RUN sin puntos)",
  "purpose": "Desatendido | General | Presencial",
  "metadata": {
    "nombreDocumento": "Resolución 2026-0042",
    "descripcion": "Resolución de pago",
    "tipoDocumento": "RES"
  }
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "ticketId": "firma-ticket-uuid",
  "estado": "Pendiente",
  "fechaCreacion": "2026-04-01T10:00:00Z"
}
```

### GET /api/firmas/tickets/{id}

**Response `200 OK`:**
```json
{
  "id": "guid",
  "ticketId": "firma-ticket-uuid",
  "estado": "Firmado | Error | Pendiente | Enviado",
  "fechaEnvio": "2026-04-01T10:00:05Z",
  "fechaFirma": "2026-04-01T10:00:30Z",
  "documentoFirmadoUrl": "https://storage/documentos/guid_firmado.pdf",
  "firmante": { "run": "12345678-9", "nombre": "Juan Pérez" },
  "algoritmo": "SHA256withRSA",
  "certificadoEmisor": "FirmaGob - Subsecretaría General de Gobierno",
  "intentos": 1,
  "error": null
}
```

### POST /api/firmas/tickets/{id}/validate

**Response `200 OK`:**
```json
{
  "valido": true,
  "integro": true,
  "identidadFirmante": "Juan Pérez (RUN: 12.345.678-9)",
  "certificadoValido": true,
  "noRepudio": true,
  "fechaFirma": "2026-04-01T10:00:30Z",
  "detalle": "Firma electrónica avanzada válida. Certificado emitido por FirmaGob."
}
```

### GET /api/firmas/historial

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| documentoId | guid | Opcional (filtrar por documento) |
| firmanteRun | string | Opcional |
| estado | string | Opcional |
| fechaDesde | date | Opcional |
| fechaHasta | date | Opcional |
| pagina | int | Default: 1 |
| tamanoPagina | int | Default: 50 |

### Configuración

```json
{
  "entity": "CODIGO_INSTITUCION",
  "apiTokenKey": "encrypted",
  "secretKey": "encrypted",
  "timeoutSegundos": 60,
  "maxReintentos": 3,
  "purposeDefault": "Desatendido",
  "urlBase": "https://api.firma.digital.gob.cl"
}
```

### Validaciones

- **Firmante RUN:** formato válido chileno. El RUN del firmante debe existir en el sistema y tener rol Firmante o Ministro de Fe.
- **Documento:** debe existir y no estar ya firmado. Debe tener un documento online asociado.
- **Timeout:** 60s por defecto, configurable.
- **Reintentos:** 3 intentos automáticos con backoff exponencial (1s, 2s, 4s) en errores 5xx.
- **Formatos de firma:**
  - `Desatendido`: firma automática sin interacción del usuario (ej: firma masiva).
  - `General`: requiere OTP enviado al firmante.
  - `Presencial`: requiere token físico del firmante.
- No se puede re-firmar un documento ya firmado (crear nueva versión primero).
- El firmante debe tener ClaveÚnica activa para los modos General y Presencial.

### Transiciones de Estado

```
Ticket:
  [Crear] → Pendiente → [Enviar a FirmaGob] → Enviado → [Firmado] → Firmado
                                                      → [Error] → Error → [Reintentar] → Enviado

Documento (post-firma):
  Firmado → [Adjuntar PDF Firmado] → Documento con PDF firmado
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST /api/firmas/tickets | Administrador, Firmante, Ministro de Fe |
| GET /api/firmas/tickets/{id} | Administrador, Firmante, Ministro de Fe |
| POST .../tickets/{id}/validate | Administrador, Firmante, Ministro de Fe |
| GET /api/firmas/historial | Administrador, Firmante, Ministro de Fe |
| GET /api/firmas/configuracion | Administrador |
| PUT /api/firmas/configuracion | Administrador |

### Integraciones

| Servicio | Endpoint | Propósito |
|----------|----------|-----------|
| FirmaGob API | `POST /firma/v2/files/tickets` | Enviar para firma |
| FirmaGob API | `GET /firma/v2/files/tickets/{ticketId}` | Consultar estado |
| FirmaGob API | `POST /firma/v2/files/tickets/{ticketId}/validate` | Validar firma |

Autenticación con JWT firmado usando ENTITY, API_TOKEN_KEY, RUN, SECRET_KEY + timestamp.

### Eventos

| Evento | Disparador |
|--------|------------|
| FirmaSolicitada | POST /firmas/tickets exitoso |
| FirmaCompletada | Callback de FirmaGob o polling detecta estado Firmado |
| FirmaFallida | Error después de 3 reintentos |
| FirmaValidada | POST /firmas/tickets/{id}/validate exitoso |
| DocumentoFirmadoAdjuntado | PDF firmado almacenado como adjunto del documento |

---

## 19. Marcaje de Tiempo

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/marcajes` | Registrar marcaje (móvil, web, QR, presencial) |
| GET | `/api/marcajes` | Historial de marcajes del usuario autenticado |
| GET | `/api/marcajes/hoy` | Marcajes de hoy del usuario |
| GET | `/api/marcajes/funcionario/{id:guid}` | Historial por empleado (admin/RRHH) |
| GET | `/api/marcajes/reporte-mensual` | Reporte mensual de asistencia |
| POST | `/api/control-horario/marcar` | Marcar entrada/salida desde escritorio |
| GET | `/api/control-horario/historial` | Historial control horario escritorio |
| GET | `/api/control-horario/exportar` | Exportar control horario a Excel |
| GET | `/api/marcajes/dashboard` | Dashboard de tiempo real (quiénes están presentes) |
| GET | `/api/marcajes/balance-horas-extras` | Balance de horas extras del período |

### POST /api/marcajes

**Request Body:**
```json
{
  "tipo": "entrada | salida | pausa | ausencia | hora_extra",
  "metodo": "presencial | movil | web | qr | escritorio",
  "fechaHora": "2026-04-01T08:30:00Z (opcional, default: server time)",
  "ubicacion": {
    "latitud": -33.456,
    "longitud": -70.648,
    "precision": 10
  },
  "qrCode": "string (opcional, si metodo=qr)",
  "fotoReconocimiento": "base64 (opcional, si aplica)"
}
```

**Response `201 Created`:**
```json
{
  "id": "guid",
  "tipo": "entrada",
  "fechaHora": "2026-04-01T08:30:00Z",
  "metodo": "movil",
  "dentroGeocerca": true,
  "reconocimientoFacialValido": null,
  "jornada": {
    "entrada": "08:30",
    "salida": null,
    "pausas": [],
    "horasTrabajadas": null
  }
}
```

**Response `400 Bad Request`:**
```json
{
  "error": "Fuera de geocerca permitida",
  "ubicacionActual": { "latitud": -33.456, "longitud": -70.648 },
  "geocerca": { "centro": { "latitud": -33.450, "longitud": -70.640 }, "radioMetros": 100 }
}
```

### GET /api/marcajes/hoy

**Response `200 OK`:**
```json
{
  "fecha": "2026-04-01",
  "marcajes": [
    { "tipo": "entrada", "hora": "08:30", "metodo": "movil" },
    { "tipo": "pausa", "hora": "13:00", "metodo": "web" },
    { "tipo": "salida", "hora": "14:00", "metodo": "web" },
    { "tipo": "entrada", "hora": "15:00", "metodo": "web" },
    { "tipo": "salida", "hora": "18:00", "metodo": "movil" }
  ],
  "resumen": {
    "horasTrabajadas": 8.5,
    "horasPausa": 1.0,
    "atrasoMinutos": 0,
    "estado": "Completo"
  },
  "alertaAtraso": false
}
```

### POST /api/control-horario/marcar

**Request Body:**
```json
{
  "tipo": "entrada | salida"
}
```

**Nota:** Solo disponible desde PC (no smartphone). Validado por User-Agent.

### GET /api/marcajes/dashboard

**Response `200 OK`:**
```json
{
  "fecha": "2026-04-01",
  "totalFuncionarios": 50,
  "presentes": 42,
  "ausentes": 5,
  "enPausa": 3,
  "enTeletrabajo": 8,
  "atrasados": 2,
  "ultimaActualizacion": "2026-04-01T09:00:00Z",
  "funcionarios": [
    {
      "id": "guid",
      "nombre": "Juan Pérez",
      "departamento": "Legal",
      "ultimoMarcaje": { "tipo": "entrada", "hora": "08:30" },
      "estado": "Presente",
      "atrasado": false
    }
  ]
}
```

### GET /api/marcajes/reporte-mensual

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| mes | int | Obligatorio |
| anio | int | Obligatorio |
| departamentoId | guid | Opcional |
| funcionarioId | guid | Opcional |
| formato | string | `json` (default) o `excel` |

### GET /api/marcajes/balance-horas-extras

**Query Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| fechaDesde | date | Obligatorio |
| fechaHasta | date | Obligatorio |
| funcionarioId | guid | Opcional (default: autenticado) |

**Response `200 OK`:**
```json
{
  "funcionario": { "id": "guid", "nombre": "Juan Pérez" },
  "periodo": { "desde": "2026-03-01", "hasta": "2026-03-31" },
  "horasTrabajadas": 184,
  "horasContrato": 180,
  "horasExtras": 4,
  "horasExtrasCompensacion": 2,
  "horasExtrasPago": 2,
  "detalle": [
    { "fecha": "2026-03-15", "horasExtras": 2, "modalidad": "compensacion" },
    { "fecha": "2026-03-20", "horasExtras": 2, "modalidad": "pago" }
  ]
}
```

### Validaciones

- **Geocerca:** si está configurada para el método, validar que la ubicación esté dentro del perímetro.
- **Reconocimiento facial:** opcional, si configurado. Fallo no bloquea pero se registra.
- **Control horario escritorio:** solo desde PC (User-Agent no contiene "Mobile" o "Android").
- **Duplicados:** no se permiten dos marcajes del mismo tipo en menos de 1 minuto.
- **Secuencia entrada/salida:** se valida que no haya dos entradas consecutivas sin salida intermedia (warning, no bloqueante).
- **Atraso:** configurable por institución (default: después de 08:35).
- **Habilitación selectiva:** administrador puede habilitar/deshabilitar control horario por usuario.

### Transiciones de Estado

N/A (registro de eventos de tiempo, no máquina de estados).

Flujo de jornada:
```
[Entrada] → Trabajando → [Pausa] → En Pausa → [Reanudar] → Trabajando → [Salida] → Jornada Completa
```

### Permisos

| Endpoint | Roles |
|----------|-------|
| POST /api/marcajes | Administrador, Usuario, Operador (todos los funcionarios) |
| GET /api/marcajes | Administrador, Usuario (propios), Operador (propios) |
| GET /api/marcajes/hoy | Administrador, Usuario, Operador |
| GET /api/marcajes/funcionario/{id} | Administrador, RRHH |
| GET .../reporte-mensual | Administrador, RRHH |
| POST /api/control-horario/marcar | Usuarios con control horario habilitado |
| GET /api/control-horario/historial | Usuario (propio), Administrador (todos) |
| GET /api/control-horario/exportar | Administrador, RRHH |
| GET .../dashboard | Administrador, RRHH |
| GET .../balance-horas-extras | Administrador (todos), Usuario (propio) |

### Integraciones

| Servicio | Propósito |
|----------|-----------|
| GPS / Geolocalización API | Validación de geocerca |
| Reconocimiento facial | Servicio de biometría (opcional) |
| relojcontrol.com | Sincronización con reloj control presencial |

### Eventos

| Evento | Disparador |
|--------|------------|
| MarcajeRegistrado | POST /marcajes exitoso |
| AtrasoDetectado | Marcaje después de hora configurada (08:35 default) |
| FueraGeocerca | Marcaje fuera del perímetro permitido |
| JornadaCompleta | Marcaje de salida cierra la jornada del día |
| AlertaAtraso | Notificación automática al usuario + jefatura |
| ReporteMensualGenerado | GET /reporte-mensual (se puede programar) |
| ControlHorarioMarcado | POST /control-horario/marcar exitoso |

---

## Resumen de Endpoints

| Módulo | Endpoints |
|--------|-----------|
| 1. Inbox | 8 |
| 2. Registro Documentos | 5 |
| 3. Consulta Documentos | 2 |
| 4. Expedientes | 18 |
| 5. Detalle Documento | 14 |
| 6. Documento Online | 6 |
| 7. Despacho y Derivación | 6 |
| 8. Archivadores | 7 |
| 9. Reportes | 4 |
| 10. Proveedores | 8 |
| 11. DocDigital | 6 |
| 12. Email Corporativo | 6 |
| 13. Facturas DTE | 8 |
| 14. Seguridad y Autenticación | 21 |
| 15. OIRS | 13 |
| 16. Portal Ciudadano | 18 |
| 17. RRHH | 22 |
| 18. Firma Electrónica | 6 |
| 19. Marcaje de Tiempo | 12 |
| **Total** | **~190 endpoints** |

---

## Roles del Sistema

| Rol | Descripción |
|-----|-------------|
| Administrador | Acceso total al sistema |
| Usuario | Acceso estándar (crear, derivar, bandeja) |
| Operador | Gestión operativa (Oficina Partes, OIRS) |
| Ministro de Fe | Validación y firma de documentos |
| Receptor | Recepción y derivación de documentos |
| Firmante | Firma electrónica de documentos |
| RRHH | Gestión de recursos humanos |
| Jefatura | Aprobación de permisos y horas extras |
| Tesorería | Gestión de pagos (facturas) |
| Aprobador | Aprobación en workflows (decretos, facturas) |
| Revisor | Revisión en workflows especializados |

---

## Integraciones Externas

| Servicio | Endpoint Base | Propósito |
|----------|---------------|-----------|
| DocDigital | `https://api.doc.digital.gob.cl` | Comunicaciones oficiales del Estado |
| FirmaGob | `https://api.firma.digital.gob.cl` | Firma electrónica avanzada |
| ClaveÚnica | `https://accounts.claveunica.gob.cl` | Autenticación OIDC |
| SII DTE | `https://www.sii.cl` | Recepción de DTE |
| ChileProveedor | `https://www.chileproveedor.cl` | Verificación de proveedores |
| Mercado Público | `https://www.mercadopublico.cl` | Órdenes de compra |
| relojcontrol.com | API externa | Validación de asistencia RRHH |

---

## Eventos Globales del Sistema

| # | Evento | Módulo | Canal |
|---|--------|--------|-------|
| 1 | DocumentoCreado | 2 | Sistema |
| 2 | DocumentoDerivado | 1, 7 | Email + Sistema |
| 3 | DocumentoRecibido | 1, 7 | Sistema |
| 4 | DocumentoFirmado | 18 | Email |
| 5 | DocumentoDespachado | 7 | Sistema |
| 6 | DocumentoAnulado | 1 | Email |
| 7 | ExpedienteCreado | 4 | Sistema |
| 8 | EstadoExpedienteCambiado | 4 | Sistema |
| 9 | TareaCreada | 5 | Email + Sistema |
| 10 | TareaCompletada | 5 | Sistema |
| 11 | FacturaRecibida | 13 | Email + Sistema |
| 12 | FacturaAprobada | 13 | Sistema |
| 13 | FacturaPagada | 13 | Email |
| 14 | OIRSCreado | 15 | Email + SMS |
| 15 | OIRSRespondido | 15 | Email + SMS |
| 16 | PermisoSolicitado | 17 | Sistema |
| 17 | PermisoAprobado | 17 | Email |
| 18 | LicenciaRegistrada | 17 | Sistema |
| 19 | LiquidacionFirmada | 17 | Email |
| 20 | MarcajeRegistrado | 19 | Sistema |
| 21 | AtrasoDetectado | 19 | Sistema |
| 22 | UsuarioBloqueado | 14 | Sistema |
| 23 | PrestamoVencido | 8 | Email |
| 24 | AlertaPlazoOIRS | 15 | Sistema |

---

## 20. Administración del Sistema

### Propósito

Gestión centralizada de configuración, usuarios, roles, departamentos, integraciones, auditoría y respaldos del sistema. Solo accesible por rol Administrador.

### Endpoints

#### Usuarios

| Método | Endpoint | Descripción | Response |
|--------|----------|-------------|----------|
| GET | `/api/admin/usuarios` | Listar usuarios | `200 PaginatedResult<UsuarioDto>` |
| GET | `/api/admin/usuarios/{id}` | Obtener usuario | `200 UsuarioDto` |
| POST | `/api/admin/usuarios` | Crear usuario | `201 UsuarioDto` |
| PUT | `/api/admin/usuarios/{id}` | Actualizar usuario | `200 UsuarioDto` |
| PUT | `/api/admin/usuarios/{id}/activar` | Activar usuario | `200 Ok` |
| PUT | `/api/admin/usuarios/{id}/desactivar` | Desactivar usuario | `200 Ok` |
| POST | `/api/admin/usuarios/{id}/reset-password` | Resetear contraseña | `200 { newPassword }` |

**Request (POST/PUT):**
```json
{
  "rut": "12.345.678-9",
  "nombre": "Juan Pérez",
  "email": "jperez@municipalidad.cl",
  "rolId": "guid",
  "departamentoId": "guid?",
  "activo": true
}
```

**Validaciones:**
- RUT único, formato chileno válido
- Email único en el sistema
- No se puede desactivar el último administrador
- No se puede eliminar usuario con documentos activos como responsable

**Permisos:** Administrador

---

#### Roles

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/admin/roles` | Listar roles con permisos |
| GET | `/api/admin/roles/{id}` | Obtener rol |
| POST | `/api/admin/roles` | Crear rol |
| PUT | `/api/admin/roles/{id}` | Actualizar rol |
| DELETE | `/api/admin/roles/{id}` | Eliminar rol (si no tiene usuarios) |

**Request (POST/PUT):**
```json
{
  "nombre": "Revisor",
  "permisos": ["documentos.leer", "documentos.crear", "bandeja.derivar"]
}
```

**Validaciones:**
- Nombre único
- No eliminar roles del sistema (Administrador, Usuario, Operador, etc.)
- No eliminar rol con usuarios asignados

**Permisos:** Administrador

---

#### Departamentos

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/admin/departamentos` | Listar departamentos |
| GET | `/api/admin/departamentos/{id}` | Obtener departamento |
| POST | `/api/admin/departamentos` | Crear departamento |
| PUT | `/api/admin/departamentos/{id}` | Actualizar departamento |
| DELETE | `/api/admin/departamentos/{id}` | Eliminar (si no tiene usuarios) |

**Request:**
```json
{
  "nombre": "Oficina de Partes",
  "codigo": "OP"
}
```

**Permisos:** Administrador

---

#### Configuración General

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/admin/configuracion` | Obtener configuración actual |
| PUT | `/api/admin/configuracion` | Actualizar configuración |

**Request:**
```json
{
  "nombreOrganismo": "Municipalidad de Limache",
  "politicaPassword": {
    "largoMinimo": 8,
    "requiereMayuscula": true,
    "requiereMinuscula": true,
    "requiereNumero": true,
    "requiereEspecial": false,
    "intentosMaximos": 5,
    "bloqueoHoras": 24
  },
  "mfaObligatorio": false,
  "sessionTimeoutMinutos": 60
}
```

**Permisos:** Administrador

---

#### Integraciones (APIs Externas)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/admin/integraciones` | Listar configuraciones de integraciones |
| PUT | `/api/admin/integraciones/{servicio}` | Actualizar configuración de integración |

**Servicios configurables:**
- `docdigital` — Endpoint, ClientId, ClientSecret
- `firmagob` — Entity, ApiToken, SecretKey, Purpose
- `email` — Servidor IMAP/SMTP, Puerto, Usuario, Password
- `claveunica` — ClientId, ClientSecret, RedirectUri
- `sii` — Polling interval

**Permisos:** Administrador

---

#### Auditoría

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/admin/auditoria` | Log de accesos y actividad |
| GET | `/api/admin/auditoria/exportar` | Exportar log (CSV/Excel) |

**Query params:** `fechaDesde`, `fechaHasta`, `usuarioId`, `accion`, `page`, `pageSize`

**Response:**
```json
{
  "items": [
    {
      "fecha": "2026-05-06T10:30:00",
      "usuario": "Juan Pérez",
      "accion": "Login",
      "detalle": "Inicio de sesión desde IP 192.168.1.100",
      "ip": "192.168.1.100",
      "userAgent": "Mozilla/5.0..."
    }
  ],
  "total": 1500,
  "page": 1,
  "pageSize": 50
}
```

**Permisos:** Administrador

---

#### Respaldos

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/admin/respaldos` | Listar respaldos disponibles |
| POST | `/api/admin/respaldos` | Iniciar backup manual |
| GET | `/api/admin/respaldos/{id}/descargar` | Descargar backup |
| PUT | `/api/admin/respaldos/configuracion` | Programación de backups |

**Request (programación):**
```json
{
  "frecuencia": "diario",
  "hora": "02:00",
  "retencionDias": 30,
  "tipo": "completo"
}
```

**Eventos:**
| Evento | Descripción |
|--------|-------------|
| BackupIniciado | Se inició backup automático/manual |
| BackupCompletado | Backup finalizado exitosamente |
| BackupFallido | Error durante el backup |

**Permisos:** Administrador
