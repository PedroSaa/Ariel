# DocFlow 8 Infinity — Especificación Global de Módulos

> Versión 1.0 — Consolidación de todos los módulos del sistema

## Tabla de Contenidos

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
13. [Facturas DTE (Documentos Tributarios Electrónicos)](#13-facturas-dte-documentos-tributarios-electrónicos)
14. [Seguridad y Autenticación](#14-seguridad-y-autenticación)
15. [OIRS (Oficina de Información, Reclamos y Sugerencias)](#15-oirs-oficina-de-información-reclamos-y-sugerencias)
16. [Portal Ciudadano (Portal Vecino)](#16-portal-ciudadano-portal-vecino)
17. [RRHH (Recursos Humanos)](#17-rrhh-recursos-humanos)
18. [Firma Electrónica (FirmaGob)](#18-firma-electrónica-firmagob)
19. [Marcaje de Tiempo](#19-marcaje-de-tiempo)
20. [Administración](#20-administración)

---

## 1. Inbox (Bandeja de Entrada)

### Propósito

Mostrar documentos pendientes del usuario con filtros por fecha y búsqueda full-text.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Mostrar documentos en rango de fechas | DEBE |
| 2 | Navegación entre sub-bandejas | DEBE |
| 3 | Expansión de filtros adicionales | DEBERÍA |
| 4 | Acciones sobre documentos | DEBE |
| 5 | Indicadores visuales | DEBE |

### Sub-bandejas

| Sub-bandeja | Descripción |
|------------|-------------|
| Principal | Documentos pendientes del usuario |
| DocDigital del Gob. | Documentos del gobierno digital |
| Email | Documentos recibidos por email |
| Facturas | DTE del SII |
| Órdenes de Compra | Órdenes de compra |

### Filtros

**Iniciales:** Fecha (rango), Texto libre (full-text)

**Adicionales (+):** Formato, Número, Correlativo, Materia, Destino Interno, Formato

### Acciones

| Acción | Descripción |
|--------|-------------|
| Recibir | Confirmar recepción |
| Derivar | Enviar a usuario/departamento |
| Reenviar | Reenviar a otro destinatario |
| Devolver | Devolver al originador |
| Archivar | Archivar documento |
| Anular | Anular documento |
| Destacar | Marcar como destacado |

### Indicadores Visuales

| Indicador | Descripción |
|-----------|-------------|
| T | Tareas |
| I | Imagen |
| A | Adjuntos |
| R | Referencias |
| O | Observaciones |
| F | Firmado |

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/bandeja | Bandeja de entrada |
| POST | /api/bandeja/{id}/recibir | Recibir documento |
| POST | /api/bandeja/{id}/derivar | Derivar documento |
| POST | /api/bandeja/{id}/reenviar | Reenviar documento |
| POST | /api/bandeja/{id}/devolver | Devolver documento |
| POST | /api/bandeja/{id}/archivar | Archivar documento |
| POST | /api/bandeja/{id}/anular | Anular documento |
| POST | /api/bandeja/{id}/destacar | Destacar documento |

### Escenarios

- Acceso inicial → rango por defecto (hoy - 30 días)
- Cambio de rango de fechas → filtra por `fecha_documento`
- Sin documentos → estado vacío
- Navegación entre sub-bandejas (Principal ↔ DocDigital ↔ Email ↔ Facturas)
- Expandir filtros adicionales: Formato, Número, Correlativo, Materia, Destino Interno, Formato
- Acciones: Recibir, Derivar, Destacar
- Indicadores visuales en columnas T/I/A/R/O/F

### Estados de Documento

```
Pendiente → Recibido → En Proceso → Firmado → Despachado
                                          ↘ Archivado
                          Anulado ←─────── en cualquier estado, menos firmado
                          Cerrado ←─────── estado final, posteriro al firmar
```

---

## 2. Registro de Documentos

### Propósito

Registrar documentos según 3 flujos: LLEGAN (recibidos), CIRCULAN (internos), SALEN (externos).

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Formatos de flujo (LLEGAN, CIRCULAN, SALEN) | DEBE |
| 2 | Campos requeridos por flujo | DEBE |
| 3 | Flujo estados | DEBE |
| 4 | Relaciones (Tareas, Referencias, Adjuntos, observaciones, documento online) | DEBE |
| 5 | Búsqueda/filtro de documentos | DEBE |

### Formatos de Documento por Flujo

| Flujo | Formatos | Requiere Firma |
|-------|-------|----------------|
| LLEGAN | Formatos definido por organización | ❌ |
| CIRCULAN | Formatos definido por organización| DES/INF: ✅ |
| SALEN | Formatos definido por organización| ✅ |

### Campos por Flujo

**LLEGAN (REC, PAR):**
Formato, Número, Fecha Documento, Remitente, Destinatario interno, Número doc., Fecha recepción, Materia, Fecha Vencimiento, Tareas, Referencias, Documento Online, Adjuntos, Observaciones

**CIRCULAN (MEM, DES, CIR, INF):**
Formato, Número (auto), Fecha (auto), Destinatario interno, Materia, Tareas, Referencias, Documento Online, Adjuntos, Observaciones

**SALEN (OFI, RES, ORD, CAR):**
Formato, Número (auto), Fecha (auto), Destinatario Externo, Destinatario interno, Número doc., Fecha recepción, Materia, Fecha Vencimiento, Tareas, Referencias, Documento Online, Adjuntos, Observaciones

### Máquina de Estados

**LLEGAN:** Pendiente → Recibido → En Proceso → Cerrado

**CIRCULAN:** Borrador → En Proceso → Firmado → Despachado

**SALEN:** Borrador → En Proceso → Firmado → Despachado Exterior

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/documentos | Crear documento |
| GET | /api/documentos | Listar documentos |
| GET | /api/documentos/{id} | Obtener documento |
| PUT | /api/documentos/{id} | Actualizar documento |
| DELETE | /api/documentos/{id} | Eliminar documento |

### Escenarios

- Registrar documento recibido (LLEGAN) → auto-genera Correlativo, estado=Pendiente
- Registrar documento interno (CIRCULAN) → auto-incrementa número, estado=Borrador
- Registrar documento externo (SALEN) → "Código de identificación del documento para trazabilidad, auto-incrementa número
- Validación de campos requeridos (ej: Remitente obligatorio para LLEGAN)
- Número doc. 
- Transiciones de estado: Pendiente→Recibido→En Proceso→Firmado→Archivado
- Agregar tareas, referencias, adjuntos al documento
- Búsqueda full-text, filtro por estado y departamento

---

## 3. Consulta de Documentos

### Propósito

Módulo de búsqueda avanzada con múltiples filtros y exportación.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Búsqueda por rango de fechas | DEBE |
| 2 | Búsqueda por Formato de documento | DEBE |
| 3 | Búsqueda por número y correlativo | DEBE |
| 4 | Búsqueda por materia | DEBE |
| 5 | Búsqueda por estado | DEBE |
| 6 | Búsqueda por departamento | DEBE |
| 7 | Exportación a Excel | DEBE |
| 8 | Exportación a PDF | DEBE |
| 9 | Ordenamiento de resultados | DEBE |
| 10 | Paginación (50 por página) | DEBE |
| 11 | Ver detalle desde resultados | DEBE |

### Filtros

| Campo | Formato | Descripción |
|-------|------|-------------|
| Fecha desde | fecha | Fecha inicial |
| Fecha hasta | fecha | Fecha final |
| Formato documento | selección | Formato de documento |
| Número | texto | Número externo |
| Correlativo | número | Correlativo DocFlow |
| Remitente | texto | Origen del documento |
| Destinatario | texto | Destino del documento |
| Materia | texto | Asunto (full-text) |
| Estado | selección | Estado actual |
| Departamento | selección | Departamento |

### Columnas de Resultado

Correlativo, Fecha ingreso, Formato, Número, Remitente, Destinatario, Estado, Fecha documento

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/documentos | Búsqueda con query params |

### Escenarios

- Búsqueda por rango de fechas
- Filtro por Formato(s) de documento
- Búsqueda por correlativo o número
- Búsqueda full-text en materia
- Filtro por estado o departamento
- Exportar a Excel (.xlsx) o PDF
- Ordenar por cualquier columna
- Paginación (50 items)
- Click en fila → abre detalle del documento

---

## 4. Expedientes

### Propósito

Agrupar documentos por proyecto o hito para gestión de procesos complejos.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Crear expediente | DEBE |
| 2 | Modificar expediente | DEBE |
| 3 | Cambiar estado | DEBE |
| 4 | Agregar/desvincular documentos | DEBE |
| 5 | Tree view de documentos | DEBE |
| 6 | Compartir expediente | DEBE |
| 7 | Crear carpetas/hitos | DEBE |
| 8 | Marcar hito como completado | DEBE |
| 9 | Bitácora del expediente | DEBE |
| 10 | Historial de cambios | DEBE |
| 11 | Gestión de tareas | DEBE |
| 12 | Gestión de adjuntos | DEBE |
| 13 | Referencias entre expedientes | DEBE |
| 14 | Resumen del expediente | DEBE |

### Entidades

**Expediente:** nombre, descripción, estado (Pendiente/Proceso/Cerrado), fechaCreación, usuarioCreador

**Hito/Carpeta:** nombre, descripción, fecha, estado, documentos[]

**Tarea:** título, descripción, asignado a, estado (Pendiente/En progreso/Completada), fecha límite, prioridad

**Bitácora:** fecha, usuario, acción, detalle

**Historial:** fecha, usuario, acción, campo, valorAnterior, valorNuevo

**Referencia:** expedienteReferencia, FormatoReferencia (Relacionado/Deriva de/Deriva a), descripción, fechaVínculo

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/expedientes | Listar expedientes |
| POST | /api/expedientes | Crear expediente |
| GET | /api/expedientes/{id} | Obtener expediente |
| PUT | /api/expedientes/{id} | Actualizar expediente |
| GET | /api/expedientes/{id}/documentos | Documentos del expediente |
| POST | /api/expedientes/{id}/documentos | Vincular documento |
| GET | /api/expedientes/{id}/bitacora | Bitácora |
| GET | /api/expedientes/{id}/historial | Historial |

### Escenarios

- Crear expediente → estado=Pendiente, auto-set fechaCreación y usuarioCreador
- Modificar descripción → se registra en historial
- Cambiar estado (Pendiente→Proceso→Cerrado) → se registra en bitácora
- Vincular/desvincular documentos, ver como tree
- Crear carpetas/hitos, marcar como completados
- Compartir con otros usuarios
- Gestión de tareas con notas de completación y documentos de respuesta
- Referencias cruzadas entre expedientes (y referencias inversas)
- Resumen: total documentos, total tareas, estado actual

---

## 5. Detalle de Documento

### Propósito

Visión completa de un documento: info, archivos, tareas, observaciones, referencias, historial.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Ver información del documento | DEBE |
| 2 | Gestión de tareas vinculadas | DEBE |
| 3 | Gestión de adjuntos | DEBE |
| 4 | Gestión de observaciones | DEBE |
| 5 | Gestión de referencias | DEBE |
| 6 | Ver historial de cambios | DEBE |
| 7 | Filtrar historial | DEBE |
| 8 | Cambio de estado | DEBE |
| 9 | Indicadores visuales | DEBE |
| 10 | Filtrar observaciones por Formato | DEBE |
| 11 | Distinción bitácora vs historial | DEBE |
| 12 | Exportar historial | DEBE |

### Pestañas del Detalle

**Detalle:** Formato, estado, correlativo, número, formato, categoría, subcategoría, prioridad, departamento originador, clasificación, destinos, destinos internos, origen/destinos, fechas (origen, ingreso, recepción, envío, expiración), formas de envío (medio, nombre, RUT, responsable)

**Tareas:** título, descripción, asignado a, estado (Pendiente/En progreso/Completada), fecha límite, prioridad, nota de completación, documento de respuesta

**Adjuntos:** nombre, tamaño, Formato MIME, fecha carga, usuario, acciones (descargar, eliminar, previsualizar); soporte drag & drop

**Observaciones:** observación, fecha, usuario, Formato (pública/privada/interna); ordenadas por fecha descendente; filtrar por Formato

**Referencias:** documento referencia, Formato (Relacionado/Deriva de/Deriva a), descripción, fecha vínculo; incluye referencias inversas

**Historial:** fecha, usuario, acción, detalle, estado anterior, estado nuevo; filtrar por Formato/usuario; exportar

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/documentos/{id} | Info del documento |
| GET | /api/documentos/{id}/adjuntos | Listar adjuntos |
| POST | /api/documentos/{id}/adjuntos | Subir adjunto |
| GET | /api/documentos/{id}/tareas | Listar tareas |
| POST | /api/documentos/{id}/tareas | Crear tarea |
| GET | /api/documentos/{id}/observaciones | Listar observaciones |
| POST | /api/documentos/{id}/observaciones | Agregar observación |
| GET | /api/documentos/{id}/referencias | Listar referencias |
| POST | /api/documentos/{id}/referencias | Agregar referencia |
| GET | /api/documentos/{id}/historial | Ver historial |

### Escenarios

- Ver toda la información del documento; cambiar responsable
- Crear/asignar/completar tareas con notas y documentos de respuesta
- Subir/descargar/eliminar/preview adjuntos (drag & drop)
- Agregar/editar/eliminar propias observaciones; filtrar por Formato
- Agregar/eliminar referencias; navegar al documento referenciado; ver inversas
- Ver/filtrar/exportar historial; distinguir bitácora vs historial

---

## 6. Documento Online

### Propósito

Visualizar y editar documentos online usando plantillas (.docx) asociadas al formato del documento.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Cargar plantilla según formato | DEBE |
| 2 | Editar documento online | DEBE |
| 3 | Guardar cambios | DEBE |
| 4 | Exportar a PDF | DEBE |
| 5 | Vista previa de impresión | DEBE |
| 6 | Insertar campos dinámicos | DEBE |
| 7 | Historial de versiones | DEBE |
| 8 | Restaurar versión | DEBE |
| 9 | Permisos de edición | DEBE |
| 10 | Documento como adjunto | DEBE |

### Componente

**ACEOFFIX** — Editor Word embebido en navegador (.docx)

### Entidades

- **Documento Online:** plantilla (.docx, vinculada al Formato), contenido, estado (borrador/guardado/firmado)
- **Versión:** número de versión, fecha, usuario

### Escenarios

- Cargar plantilla según Formato de Documento (ej: RESOLUCION.docx)
- Plantilla no disponible → editor en blanco con warning
- Editar texto, formato, tablas, imágenes
- Guardar cambios, confirmar persistencia
- Exportar a PDF, vista previa de impresión
- Insertar campos dinámicos (fecha, número de documento)
- Ver/restaurar historial de versiones
- Solo usuarios con permiso pueden editar
- Auto-guardar documento como adjunto

---

## 7. Despacho y Derivación

### Propósito

Gestionar flujo de documentos desde creación hasta despacho final.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Derivar documento | DEBE |
| 2 | Recibir documento | DEBE |
| 3 | Enviar a Oficina de Partes | DEBE |
| 4 | Despachar documento | DEBE |
| 5 | Derivaciones paralelas | DEBE |
| 6 | Workflow de aprobación | DEBE |
| 7 | Reenviar documento | DEBE |
| 8 | Devolver documento | DEBE |
| 9 | Derivación con observación | DEBE |
| 10 | Tracking de movimientos | DEBE |
| 11 | Flujos especializados | DEBE |
| 12 | Plazos de derivación | DEBE |
| 13 | Anulación de documento | DEBE |

### Flujo Principal

```
CREAR → DERIVAR → RECIBIR → FIRMAR → OFICINA DE PARTES → DESPACHO
```

### Flujos Especializados

| # | Flujo | Roles |
|---|-------|-------|
| 1 | Decreto Sección 1 y 2 Pagos | Revisor → Aprobador → Firmante |
| 2 | Decreto Subsidios | Revisor → Aprobador → Firmante |
| 3 | Pago Facturas | Solicitante → Aprobador → Tesorería |
| 4 | Decretos Personal | RRHH → Director → Firmante |
| 5 | Visación Bases Licitación | Comité → Fiscal → Firmante |
| 6 | Transparencia Activa | Responsable → Publicador |
| 7 | Transparencia Pasiva/SAI | Receptor → Analista → Respuesta |
| 8 | Tramitación Libre | Configurable |
| 9 | Oficios DocDigital | Usuario → Oficina de Partes → Despacho |

### API Endpoints

Usa los endpoints de bandeja (Recibir, Derivar, Reenviar, Devolver, Archivar, Anular) más los del detalle de documento.

### Escenarios

- Derivar a usuario o departamento → aparece en su bandeja
- Recibir documento derivado → estado cambia a Recibido
- Enviar a Oficina de Partes para despacho exterior
- Despacho final → estado cambia a Despachado
- Derivaciones paralelas (múltiples destinos simultáneos)
- Workflow de aprobación (aprobadores secuenciales)
- Reenviar/devolver al originador
- Agregar observación al derivar
- Tracking completo de movimientos; alertas de plazo
- Admin puede anular documento

---

## 8. Archivadores y Carpetas

### Propósito

Gestión física de documentos organizados por año, mes y caja/kardex.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Crear archivador | DEBE |
| 2 | Modificar archivador | DEBE |
| 3 | Consultar archivador | DEBE |
| 4 | Registro de préstamo | DEBE |
| 5 | Registro de devolución | DEBE |
| 6 | Préstamos activos | DEBE |
| 7 | Control de vencimiento de préstamos | DEBE |
| 8 | Búsqueda en archivadores | DEBE |
| 9 | Organización por año/mes/caja | DEBE |
| 10 | Exportación de inventario | DEBE |
| 11 | Estados de archivador | DEBE |

### Entidades

**Archivador:** año, mes, caja/kardex, descripción, estado (Archivado/Activo/En préstamo)

**Préstamo:** documento, usuario_prestatario, fecha_préstamo, fecha_devolución

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/archivadores | Listar archivadores |
| POST | /api/archivadores | Crear archivador |
| GET | /api/archivadores/{id} | Obtener archivador |
| PUT | /api/archivadores/{id} | Actualizar archivador |
| POST | /api/archivadores/{id}/prestamo | Registrar préstamo |
| POST | /api/archivadores/{id}/devolucion | Registrar devolución |

### Escenarios

- Crear archivador con año, mes, caja, descripción
- Modificar descripción
- Ver contenido del archivador
- Registrar préstamo → estado cambia a "En préstamo"
- Registrar devolución → estado cambia a "Archivado"
- Ver préstamos activos, alertas de vencimiento (>30 días)
- Buscar documentos dentro de archivadores
- Filtrar por año/mes/caja
- Exportar inventario a Excel/PDF

---

## 9. Reportes

### Propósito

Generación de reportes y estadísticas con múltiples filtros y formatos de exportación.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Reporte por correlativos | DEBE |
| 2 | Reporte por rango de fechas | DEBE |
| 3 | Reporte de despacho interno | DEBE |
| 4 | Reporte diario/mensual | DEBE |
| 5 | Reporte de documentos no recibidos | DEBE |
| 6 | Filtros configurables | DEBE |
| 7 | Exportación a pantalla | DEBE |
| 8 | Exportación a Excel | DEBE |
| 9 | Exportación a PDF | DEBE |
| 10 | Gráficos estadísticos | DEBE |
| 11 | Programación de reportes | DEBERÍA |
| 12 | Historial de reportes | DEBERÍA |

### Filtros Comunes

Fecha inicio/fin, Formato documento, Departamento, Correlativo inicio/fin

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/reportes | Generar reporte |
| GET | /api/reportes/{id}/descargar | Descargar reporte |

### Escenarios

- Generar por correlativo, por rango de fechas, por departamento
- Reporte diario/mensual por departamento y formato
- Documentos no recibidos
- Aplicar múltiples filtros simultáneamente
- Ver en pantalla, exportar a Excel/PDF
- Gráficos de barras/tortilla
- Programar reportes automáticos (ej: mensual)
- Historial de reportes generados

---

## 10. Proveedores

### Propósito

Gestión de información de proveedores externos con integración ChileProveedor y Mercado Público.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Registro de nuevo proveedor | DEBE |
| 2 | Modificación de datos | DEBE |
| 3 | Activar/desactivar proveedor | DEBE |
| 4 | Verificación con ChileProveedor | DEBE |
| 5 | Búsqueda de proveedores | DEBE |
| 6 | Historial de transacciones | DEBE |
| 7 | Integración con Mercado Público | DEBERÍA |

### Entidades

**Proveedor:** RUT, Nombre (razón social), Giro, Dirección, Teléfono, Email, Contacto, Estado (Activo/Inactivo)

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/proveedores | Listar proveedores |
| POST | /api/proveedores | Crear proveedor |
| GET | /api/proveedores/{id} | Obtener proveedor |
| PUT | /api/proveedores/{id} | Actualizar proveedor |
| PUT | /api/proveedores/{id}/activar | Activar proveedor |
| PUT | /api/proveedores/{id}/desactivar | Desactivar proveedor |

### Escenarios

- Registrar proveedor → estado=Activo; RUT duplicado rechazado; formato RUT inválido rechazado
- Modificar datos del proveedor
- Activar/desactivar (inactivos no aparecen en búsquedas activas)
- Verificar contra ChileProveedor (auto-completar o warning si no encontrado)
- Buscar por nombre, RUT o giro
- Ver historial de transacciones (facturas, órdenes de compra, documentos)
- Sincronizar órdenes de compra desde Mercado Público

---

## 11. DocDigital (Gobierno Digital)

### Propósito

Integración con la plataforma DocDigital del Estado chileno para comunicaciones oficiales.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Leer bandeja DocDigital | DEBE |
| 2 | Registrar documento DocDigital en DocFlow | DEBE |
| 3 | Enviar documento a DocDigital | DEBE |
| 4 | Sincronización automática (polling) | DEBE |
| 5 | Tracking de estado en DocDigital | DEBE |
| 6 | Descarga de PDF desde DocDigital | DEBE |

### Configuración

- **Endpoint:** `https://api.doc.digital.gob.cl`
- **Protocolo:** REST/OAuth2
- **Polling:** cada 15 minutos (configurable)

### API Endpoints (Externos)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | api.doc.digital.gob.cl/api/v1/bandeja/entrada | Leer bandeja DocDigital |

### API Endpoints (Internos)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/docdigital/bandeja | Bandeja DocDigital |
| POST | /api/docdigital/registrar | Registrar en DocFlow |
| GET | /api/docdigital/documentos | Lista de documentos |
| POST | /api/docdigital/enviar | Enviar a DocDigital |

### Estados de Tracking

Pendiente → Entregado → Lectura → Archivado

### Escenarios

- Leer bandeja DocDigital vía OAuth2 → obtener documentos pendientes
- Error de autenticación (401) → mensaje de error claro
- Registrar documento DocDigital en DocFlow (Formato=REC, Cite=DocDigital:F123, estado=Pendiente)
- Registro duplicado → error
- Enviar documento firmado (Firmado) a DocDigital para distribución
- Enviar documento sin firmar → error
- Polling automático cada 15min
- Trackear estado de distribución (Pendiente/Entregado/Lectura/Archivado)
- Descargar PDF oficial desde DocDigital, almacenar como adjunto

---

## 12. Email Corporativo

### Propósito

Módulo de integración con correo electrónico para recibir y procesar emails como documentos.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Conexión IMAP/POP3 | DEBE |
| 2 | Recepción automática (polling) | DEBE |
| 3 | Conversión de email a documento | DEBE |
| 4 | Reglas de clasificación | DEBE |
| 5 | Plantillas de email (auto-reply) | DEBERÍA |
| 6 | Historial de polling | DEBE |
| 7 | Múltiples cuentas | DEBERÍA |

### Configuración

| Protocolo | Puerto | Función |
|----------|--------|---------|
| IMAP | 993 | Lectura de correos |
| POP3 | 995 | Descarga de correos |
| SMTP | 587 | Envío de notificaciones |

**Proveedores:** Gmail (G Suite), Microsoft Office 365, SSO, MFA

### Escenarios

- Conectar a servidor IMAP exitosamente → listar bandeja
- Error de conexión → mensaje claro
- Polling automático descarga emails no leídos
- Auto-clasificación por reglas (dominio remitente → Facturas, patrón asunto → Formato)
- Convertir email a documento DocFlow (Formato=MEMO, estado=Pendiente, adjuntos extraídos)
- Auto-reply con plantilla al recibir
- Log de cada ejecución de polling (emails recibidos, clasificados, errores)
- Múltiples cuentas procesadas independientemente

---

## 13. Facturas DTE (Documentos Tributarios Electrónicos)

### Propósito

Recepción y gestión de DTE del SII: validación, aprobación, y gestión de facturas.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Recepción automática del SII | DEBE |
| 2 | Validación de timbre electrónico | DEBE |
| 3 | Registro en bandeja | DEBE |
| 4 | Vinculación a expediente/contrato | DEBE |
| 5 | Formatos DTE (33,34,56,61,52) | DEBE |
| 6 | Workflow de aprobación | DEBE |
| 7 | Registro de pago | DEBE |
| 8 | Integración Mercado Público | DEBERÍA |
| 9 | Verificación ChileProveedor | DEBERÍA |
| 10 | Sub-bandejas de facturas | DEBE |
| 11 | Exportación libro de compras | DEBERÍA |
| 12 | Notificación de nuevas facturas | DEBE |
| 13 | Extracción automática de XML DTE | DEBE |

### Formatos de DTE

| Código | Descripción |
|--------|-------------|
| 33 | Factura electrónica |
| 34 | Factura exenta |
| 56 | Nota crédito |
| 61 | Nota débito |
| 52 | Guía de despacho |

### Workflow

```
Recepción → Validación → Revisión → Aprobación → Pago
```

### Sub-bandejas

Pendientes de Revisión, Aprobadas, Pagadas, Rechazadas

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/facturas | Listar facturas |
| GET | /api/facturas/{id} | Obtener factura |
| POST | /api/facturas/{id}/validar | Validar factura |
| POST | /api/facturas/{id}/aprobar | Aprobar factura |
| POST | /api/facturas/{id}/rechazar | Rechazar factura |
| POST | /api/facturas/{id}/pagar | Registrar pago |

### Escenarios

- Polling automático del SII, descarga y registro en DocFlow
- Validar timbre electrónico SII (integridad del firm)
- Timbre inválido → marcar como inválido
- Mostrar en sub-bandeja "Pendientes de Revisión"
- Vincular factura a expediente o contrato
- Aprobar/rechazar facturas
- Registrar pago
- Verificar proveedor contra ChileProveedor
- Vincular con órdenes de compra de Mercado Público
- Auto-extraer datos del XML (RUT proveedor, monto, fecha, ítems)
- Notificación al recibir nueva factura

---

## 14. Seguridad y Autenticación

### Propósito

Autenticación, autorización y gestión de seguridad del sistema.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Login local (username/password) | DEBE |
| 2 | Login con ClaveÚnica (OIDC) | DEBE |
| 3 | Autenticación multifactor (MFA/TOTP) | DEBERÍA |
| 4 | Roles y permisos (RBAC) | DEBE |
| 5 | Gestión de usuarios | DEBE |
| 6 | Gestión de roles | DEBE |
| 7 | Sesiones JWT (access + refresh) | DEBE |
| 8 | Refresh token con rotación | DEBE |
| 9 | Logout e invalidación | DEBE |
| 10 | Políticas de contraseña | DEBE |
| 11 | Bloqueo de cuentas (5 intentos) | DEBE |
| 12 | Auditoría de accesos | DEBE |
| 13 | Integración FirmaGob | DEBE |

### Roles y Permisos

| Rol | Bandeja | Crear | Derivar | Firmar | Admin | Reportes |
|-----|---------|-------|---------|--------|-------|----------|
| Administrador | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Usuario | ✓ | ✓ | ✓ | ✗ | ✗ | Ver |
| Operador | ✓ | ✓ | ✓ | ✗ | ✗ | Ver |
| Ministro de Fe | ✓ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Receptor | ✓(recibir) | ✗ | ✓ | ✗ | ✗ | ✗ |
| Firmante | ✓ | ✗ | ✗ | ✓ | ✗ | ✗ |

### Política de Contraseñas

Mínimo 8 caracteres, 1 mayúscula, 1 minúscula, 1 número. Bloqueo después de 5 intentos fallidos.

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/auth/login | Iniciar sesión |
| POST | /api/auth/logout | Cerrar sesión |
| POST | /api/auth/refresh | Refrescar token |
| GET | /api/auth/me | Usuario actual |
| GET | /api/auth/claveunica | Redirige a OIDC |
| GET | /api/auth/claveunica/callback | Callback OIDC |
| POST | /api/auth/mfa/enable | Habilitar MFA |
| POST | /api/auth/mfa/verify | Verificar código MFA |
| POST | /api/auth/mfa/disable | Deshabilitar MFA |
| GET | /api/usuarios | Listar usuarios |
| GET | /api/usuarios/{id} | Obtener usuario |
| GET | /api/departamentos | Listar departamentos |
| GET | /api/Formatos-documento | Formatos de documento |
| GET | /api/estados | Estados disponibles |
| GET | /api/categorias | Categorías |

### Escenarios

- Login con credenciales válidas → JWT en cookie HttpOnly
- Login con credenciales inválidas → error "Credenciales inválidas"
- Login con ClaveÚnica → crear/actualizar usuario con datos del gobierno (RUT, nombre)
- Habilitar MFA → QR code para TOTP, verificar código para confirmar
- Login con MFA → credenciales + código TOTP requerido
- RBAC: rol=Usuario intentando acceso admin → 403 Forbidden
- JWT válido → 200 OK; JWT expirado → 401 Unauthorized
- Logout → invalidar refresh token, limpiar cookies
- Contraseña débil rechazada con error de política
- Cuenta bloqueada después de 5 intentos fallidos

### Integraciones de Seguridad

| Servicio | Endpoint | Propósito |
|----------|----------|-----------|
| ClaveÚnica | accounts.claveunica.gob.cl | Autenticación OIDC |
| FirmaGob | api.firma.digital.gob.cl | Firma electrónica avanzada |

---

## 15. OIRS (Oficina de Información, Reclamos y Sugerencias)

### Propósito

Gestión de reclamos ciudadanos con plazo legal de 20 días hábiles (DECRETO 968).

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Recepción de reclamos | DEBE |
| 2 | Derivación a departamentos | DEBE |
| 3 | Seguimiento de estado | DEBE |
| 4 | Notificaciones (email/SMS) | DEBE |
| 5 | Control de plazo legal (20 días hábiles) | DEBE |
| 6 | SAI (Sistema de Atención Integral) | DEBE |
| 7 | Respuesta completa para cierre | DEBE |
| 8 | Plantillas de respuesta | DEBERÍA |
| 9 | Informes OIRS | DEBERÍA |
| 10 | Indicadores de gestión | DEBERÍA |
| 11 | Historial de respuestas | DEBE |

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/oirs | Listar reclamos |
| POST | /api/oirs | Crear reclamo |
| GET | /api/oirs/{id} | Obtener reclamo |
| PUT | /api/oirs/{id} | Actualizar estado |
| POST | /api/oirs/{id}/derivar | Derivar a departamento |

### Escenarios

- Ciudadano envía reclamo → asigna código de seguimiento
- Auto-clasificación y derivación a departamento responsable
- Seguimiento por código de seguimiento
- Notificaciones email/SMS en cambio de estado
- Alerta cuando plazo < 5 días hábiles restantes
- Cierre requiere respuesta completa
- Plantillas de respuesta predefinidas
- Generar informes/estadísticas OIRS
- Dashboard: total, resueltos, pendientes, tiempo promedio
- Historial completo de respuestas por reclamo

### Oficina Virtual OIRS (Intranet)

#### Propósito

Back-office para que funcionarios municipales gestionen, tramiten y deriven las solicitudes ciudadanas ingresadas desde el módulo OIRS del Portal Ciudadano.

#### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Bandeja de solicitudes entrantes desde portal ciudadano | DEBE |
| 2 | Derivación de solicitudes entre funcionarios/departamentos | DEBE |
| 3 | Historial de derivaciones y acciones por solicitud | DEBE |
| 4 | Respuesta oficial con generación de documento | DEBE |
| 5 | Notificaciones internas al funcionario asignado | DEBE |
| 6 | Control de plazos con alertas de vencimiento | DEBE |

#### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/oirs/oficina/bandeja | Bandeja de gestión interna |
| POST | /api/oirs/{id}/derivar-interno | Derivar a otro funcionario |
| POST | /api/oirs/{id}/responder | Registrar respuesta oficial |
| GET | /api/oirs/{id}/trazabilidad | Trazabilidad completa |

#### Escenarios

- Funcionario accede a bandeja de solicitudes pendientes desde portal ciudadano
- Toma solicitud, analiza y deriva a departamento responsable
- Destinatario recibe notificación interna y continúa la gestión
- Se registra respuesta oficial y se notifica al ciudadano
- Historial completo de cada acción sobre la solicitud

---

## 16. Portal Ciudadano (Portal Vecino)

### Propósito

Aplicación web pública (SPA) para atención ciudadana.

### URL

`app.docflow.cl/portal`

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Consulta de trámites sin autenticación | DEBE |
| 2 | OIRS digital (enviar reclamos) | DEBE |
| 3 | Verificación QR de documentos | DEBE |
| 4 | Noticias/Avisos públicos | DEBE |
| 5 | Login con ClaveÚnica | DEBE |
| 6 | Diseño responsivo | DEBE |
| 7 | Notificaciones push | DEBERÍA |
| 8 | Formularios públicos configurables | DEBERÍA |
| 9 | Accesibilidad WCAG 2.1 AA | DEBE |
| 10 | Estadísticas de acceso | DEBERÍA |
| 11 | APP móvil nativa (Android e iOS) | DEBE |
| 12 | Mapa de Servicios Municipales georreferenciado | DEBE |
| 13 | Módulo de Consultas/Encuestas Ciudadanas | DEBE |
| 14 | Módulo de Correspondencia (email al municipio) | DEBE |
| 15 | Módulo de Facturas Proveedores (ingreso y tracking) | DEBE |
| 16 | Calendario de Eventos Municipales | DEBE |
| 17 | Administración de Portal Ciudadano desde intranet | DEBE |

### Módulos

| Módulo | Descripción |
|--------|-------------|
| Consulta Trámites | Buscar por código/RUT |
| OIRS Digital | Enviar reclamos online |
| Verificación QR | Validar autenticidad de documentos |
| Noticias/Avisos | Publicaciones oficiales |
| Login ClaveÚnica | Autenticación gubernamental |
| APP Móvil Nativa | Aplicación Android e iOS con funcionalidades de gestión documental |
| Mapa de Servicios | Servicios municipales georreferenciados en mapa comunal |
| Consultas Ciudadanas | Encuestas y formularios de consulta pública |
| Correspondencia | Envío de email al municipio con adjuntos |
| Facturas Proveedores | Ingreso de facturas y seguimiento de pagos |
| Calendario Eventos | Eventos municipales visibles para la comunidad |
| Admin Portal | Módulo intranet para gestionar contenido del portal |

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/portal/tramites | Consultar trámites |
| GET | /api/portal/tramites/{id} | Detalle de trámite |
| POST | /api/portal/oirs | Enviar reclamo desde portal |
| GET | /api/portal/oirs/{codigo} | Seguimiento de reclamo |
| GET | /api/portal/noticias | Listar noticias/avisos |
| GET | /api/portal/calendario | Eventos municipales |
| GET | /api/portal/mapa | Servicios georreferenciados |
| POST | /api/portal/encuestas | Responder encuesta |
| GET | /api/portal/encuestas | Encuestas activas |
| POST | /api/portal/correspondencia | Enviar email al municipio |
| POST | /api/portal/facturas | Ingresar factura proveedor |
| GET | /api/portal/facturas/{id}/seguimiento | Tracking de pago |
| GET | /api/admin/portal/contenido | Admin: gestionar contenido portal |
| PUT | /api/admin/portal/contenido/{id} | Admin: actualizar contenido |

### Escenarios

- Buscar trámites por código o RUT (sin login)
- Enviar reclamo online → recibir código de seguimiento
- Seguir estado del reclamo por código
- Escanear QR → validar autenticidad del documento
- Ver noticias/avisos públicos
- Login con ClaveÚnica → servicios personalizados
- Diseño responsive/móvil
- Suscribirse a notificaciones push
- Formularios públicos configurables por admin
- Auditoría de accesibilidad WCAG 2.1 AA
- APP móvil nativa con login ClaveÚnica, consulta de documentos, Visto Bueno y firma digital
- Visualizar mapa de servicios municipales con geolocalización y detalle por punto
- Publicar y responder encuestas ciudadanas desde el portal
- Enviar email al municipio desde portal con archivos adjuntos
- Proveedor ingresa factura desde portal y consulta estado de pago en tiempo real
- Ver calendario de eventos municipales (eventos agendados por admin)
- Administrador gestiona contenido del portal desde intranet (noticias, trámites, eventos, mapa, encuestas)

---

## 17. RRHH (Recursos Humanos)

### Propósito

Gestión integral de procesos RRHH: decretos de personal, solicitudes de permisos y vacaciones, horas extras, licencias de salud, liquidaciones de sueldo, control horario y marcaje de tiempo.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Decretos de Personal (workflow) | DEBE |
| 2 | Solicitud de Vacaciones / Feriado | DEBE |
| 3 | Permisos administrativos (matrimonio, nacimiento, defunción, sindical, etc.) | DEBE |
| 4 | Gestión de Horas Extras (compensación y pago) | DEBE |
| 5 | Registro y Gestión de Licencias de Salud | DEBE |
| 6 | Registro y Gestión de Liquidaciones de Sueldo | DEBE |
| 7 | Control Horario (marcaje desde escritorio) | DEBE |
| 8 | Marcaje de Tiempo (Art. 33, Res. 38) | DEBE |
| 9 | Métodos de marcaje (presencial, móvil, web, QR) | DEBE |
| 10 | Geocerca | DEBERÍA |
| 11 | Reconocimiento facial | DEBERÍA |
| 12 | Dashboard de tiempo real | DEBE |
| 13 | Reportes de asistencia | DEBE |
| 14 | Balance de horas extras | DEBE |
| 15 | Vinculación con DocFlow | DEBE |
| 16 | Alertas de atraso | DEBE |
| 17 | Generación automática de decretos al aprobar solicitudes | DEBE |
| 18 | Firma masiva para directores/alcalde | DEBE |

### Tipos de Permisos

| Tipo | Descripción |
|------|-------------|
| Vacaciones | Feriado legal y proporcional |
| Permiso Administrativo | Sin goce de sueldo |
| Horas Extras | Trabajo extraordinario (compensación o pago) |
| Matrimonio | Permiso por matrimonio del funcionario |
| Nacimiento de Hijo/a | Postnatal, permiso por nacimiento |
| Defunción de Cónyuge | Permiso por fallecimiento |
| Defunción de Hijo/a o Gestación | Permiso por fallecimiento |
| Defunción de Pariente 1er Grado | Padres, hermanos |
| Sindical | Permiso por actividades sindicales |

### Gestión de Disponibilidad

- Administración dinámica de días y horas disponibles por tipo de permiso
- Visualización en tiempo real de días/horas restantes
- Actualización inmediata al aprobar o rechazar solicitudes

### Gestión de Horas Extras

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Solicitud con fecha, horario, cantidad de horas y motivo | DEBE |
| 2 | Modalidad: compensación o pago | DEBE |
| 3 | Generación automática de documento de solicitud listo para firma | DEBE |
| 4 | Decreto de autorización automático al aprobar | DEBE |
| 5 | Validación mensual contra sistema de asistencia (relojcontrol.com) | DEBE |
| 6 | Solo horas registradas y validadas pueden aprobarse | DEBE |
| 7 | Registro automático de horas compensadas en Módulo de Permisos | DEBE |
| 8 | Memo mensual consolidado con listado de funcionarios, horas compensación y pago | DEBE |
| 9 | Firma digital avanzada SEGPRES individual o masiva | DEBE |

### Licencias de Salud

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Registro con nombre, fecha inicio/término, tipo de licencia | DEBE |
| 2 | Número de folio o código | DEBE |
| 3 | Carga de documento digitalizado (PDF, JPG, PNG) | DEBE |
| 4 | Estado inicial "Cargada" hasta revisión RRHH | DEBE |
| 5 | Acceso a historial para el funcionario desde su perfil | DEBE |
| 6 | Panel de administración RRHH con filtros | DEBE |
| 7 | Generación automática de decreto con firma digital | DEBE |
| 8 | Firma individual o masiva | DEBE |

### Liquidaciones de Sueldo

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Registro de liquidaciones por funcionario según remuneración mensual | DEBE |
| 2 | Carga individual o masiva por mes completo y planilla | DEBE |
| 3 | Compatibilidad con archivos SMC (Sistemas Modulares Computacionales) | DEBE |
| 4 | Estado inicial "Pendiente de Firma" | DEBE |
| 5 | Firma electrónica individual o masiva por período completo | DEBE |
| 6 | Acceso y descarga en PDF desde perfil del funcionario | DEBE |
| 7 | RRHH puede consultar y reemitir liquidaciones | DEBE |

### Formatos de Marcaje

| Método | Descripción |
|--------|-------------|
| Presencial | Reloj control / terminal |
| Móvil | App con GPS |
| Web | Navegador con geolocalización |
| QR | Código QR en ubicación |
| Escritorio | Control Horario interno (solo PC, no smartphone) |

### Formatos de Registro

| Formato | Descripción |
|------|-------------|
| Entrada | Inicio de jornada |
| Salida | Fin de jornada |
| Pausa | Almuerzo/descanso |
| Ausencia | No asistencia |
| Hora extra | Horas extraordinarias |

### Control Horario (Escritorio)

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Registro de marcaciones múltiples (entrada/salida) en un mismo día | DEBE |
| 2 | Solo desde computador (no habilitado desde smartphones) | DEBE |
| 3 | Historial personal para cada usuario | DEBE |
| 4 | Perfil administrador con consulta y cálculo automático de horas/minutos | DEBE |
| 5 | Exportación a Excel de datos completos | DEBE |
| 6 | Habilitación selectiva por usuario | DEBE |

### Flujos RRHH

| Flujo | Roles |
|-------|-------|
| Decretos Personal | Revisor → Aprobador → Firmante |
| Solicitud Vacaciones / Permisos | Solicitante → Aprobador |
| Horas Extras | Solicitante → Jefatura → RRHH |
| Licencias de Salud | Funcionario → RRHH → Decreto |
| Liquidaciones de Sueldo | RRHH → Autoridad Firmante |

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/rrhh/permisos | Solicitar permiso |
| GET | /api/rrhh/permisos | Historial de permisos |
| GET | /api/rrhh/permisos/disponibilidad | Días/horas disponibles |
| POST | /api/rrhh/horas-extras | Solicitar horas extras |
| GET | /api/rrhh/horas-extras | Historial horas extras |
| POST | /api/rrhh/horas-extras/validar-mensual | Validación mensual |
| GET | /api/rrhh/horas-extras/memo-mensual | Memo mensual consolidado |
| POST | /api/rrhh/licencias | Registrar licencia |
| GET | /api/rrhh/licencias | Historial licencias |
| POST | /api/rrhh/liquidaciones | Cargar liquidación |
| GET | /api/rrhh/liquidaciones | Listar liquidaciones |
| POST | /api/rrhh/liquidaciones/firmar-masivo | Firma masiva liquidaciones |
| POST | /api/marcajes | Registrar marcaje |
| GET | /api/marcajes | Historial de marcajes |
| GET | /api/marcajes/hoy | Marcajes de hoy |
| GET | /api/marcajes/funcionario/{id} | Historial por empleado |
| POST | /api/control-horario/marcar | Marcar entrada/salida escritorio |
| GET | /api/control-horario/historial | Historial control horario |
| GET | /api/control-horario/exportar | Exportar a Excel |

### Escenarios

- Decreto de personal: workflow revisor → aprobador → firmante, multi-firma
- Solicitud de vacaciones → validar disponibilidad de días → flujo de aprobación
- Solicitud de permiso administrativo con adjuntos (certificado médico)
- Solicitud de hora extra → especificar fecha, horario, cantidad, motivo y modalidad
- Validación mensual de horas extras contra sistema de asistencia externo
- Generación automática de memo mensual consolidado para RRHH y Finanzas
- Registro de licencia de salud con folio y documento digitalizado → estado "Cargada"
- Generación automática de decreto de licencia al aprobar
- Carga masiva de liquidaciones de sueldo desde archivo SMC
- Firma electrónica masiva de liquidaciones por período
- Funcionario accede y descarga sus liquidaciones en PDF desde su perfil
- Marcaje de entrada/salida desde escritorio (control horario interno)
- Cálculo automático de horas/minutos trabajados por administrador
- Exportación de control horario a Excel
- Marcaje entrada con validación GPS (móvil)
- Marcaje salida → cálculo de horas trabajadas
- Múltiples métodos de marcaje: presencial, móvil, web, QR, escritorio
- Geocerca: dentro → permite, fuera → rechaza
- Reconocimiento facial (opcional)
- Dashboard tiempo real: quiénes están presentes
- Reportes mensuales: empleados, horas, atrasos, inasistencias
- Balance de horas extras
- Vincular marcajes con documentos oficiales
- Alerta de atraso (ej: después de 08:35)

---

## 18. Firma Electrónica (FirmaGob)

### Propósito

Integración con FirmaGob para firma electrónica avanzada de documentos.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Autenticación con JWT | DEBE |
| 2 | Firmar archivo PDF | DEBE |
| 3 | Formatos de firma (Desatendido, General, Presencial) | DEBE |
| 4 | Firma con datos adicionales (metadata) | DEBERÍA |
| 5 | Validación de firma | DEBE |
| 6 | Tracking de estados de firma | DEBE |
| 7 | Fallback presencial (firma manuscrita) | DEBERÍA |
| 8 | Historial de firmas | DEBE |
| 9 | Permisos de firma por rol | DEBE |
| 10 | Integración con workflow | DEBE |
| 11 | Timeout configurable | DEBE |
| 12 | Reintento automático (3 intentos) | DEBE |
| 13 | Logging detallado | DEBE |

### Configuración

| Campo | Descripción |
|-------|-------------|
| ENTITY | Código de la institución |
| API_TOKEN_KEY | Token de la aplicación registrada |
| RUN | RUN del firmante (sin puntos/guión) |
| PURPOSE | Formato de certificado (Desatendido, General, Presencial) |
| SECRET_KEY | Secreto para JWT |

### Estados de Firma

Pendiente → Enviado → Firmado / Error

### Formatos de Firma

| Propósito | Descripción |
|-----------|-------------|
| Desatendido | Firma automática sin interacción |
| General | Requiere OTP del firmante |
| Presencial | Token físico del firmante |

### API Endpoints (Externos - FirmaGob)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | api.firma.digital.gob.cl/firma/v2/files/tickets | Enviar para firma |
| GET | api.firma.digital.gob.cl/firma/v2/files/tickets/{ticketId} | Consultar estado |
| POST | api.firma.digital.gob.cl/firma/v2/files/tickets/{ticketId}/validate | Validar documento firmado |

### API Endpoints (Internos)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/firmas/tickets | Enviar documento para firma |
| GET | /api/firmas/tickets/{id} | Consultar estado de ticket |
| POST | /api/firmas/tickets/{id}/validate | Validar documento firmado |
| GET | /api/firmas/historial | Historial de firmas |

### Escenarios

- Generar JWT con claims: entity, api_token, run, purpose, timestamp
- Firmar PDF: convertir a base64 → POST a FirmaGob → recibir JWS firmado
- Firmar con metadata (XML/JSON incluido en pkcs7)
- Trackear estados: Pendiente → Enviado → Firmado/Error
- Validar: integridad, identidad del firmante, validez del certificado, no-repudio
- Fallback: si FirmaGob no disponible → ofrecer firma manuscrita escaneada
- Timeout: 60s por defecto, configurable
- Reintento automático: 3 intentos con backoff exponencial en errores 5xx
- Logging detallado de todos los intentos de firma
- Permisos: solo roles Firmante, Ministro de Fe, Administrador pueden firmar
- Workflow: Borrador → En Proceso → [Solicitar Firma] → Firmado → Oficina Partes → Despachado

---

## 19. Marcaje de Tiempo

### Propósito

Control de asistencia y registro de jornada según Art. 33 del Código del Trabajo y Resolución Exenta 38.

### Requisitos

| # | Requisito | Formato |
|---|-----------|------|
| 1 | Registrar marcaje (entrada/salida/pausa) | DEBE |
| 2 | Validación por GPS (geocerca) | DEBERÍA |
| 3 | Marcaje por QR | DEBERÍA |
| 4 | Marcaje desde escritorio (control horario interno) | DEBE |
| 5 | Dashboard tiempo real | DEBE |
| 6 | Reportes de asistencia | DEBE |
| 7 | Balance de horas extras | DEBE |
| 8 | Alertas de atraso | DEBE |
| 9 | Vinculación con DocFlow | DEBE |
| 10 | Historial personal de marcaciones | DEBE |
| 11 | Perfil administrador con cálculo automático de horas | DEBE |
| 12 | Exportación a Excel | DEBE |
| 13 | Habilitación selectiva por usuario | DEBE |

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/marcajes | Registrar marcaje |
| GET | /api/marcajes | Historial de marcajes |
| GET | /api/marcajes/hoy | Marcajes de hoy |
| GET | /api/marcajes/funcionario/{id} | Historial por empleado |
| POST | /api/control-horario/marcar | Marcar entrada/salida escritorio |
| GET | /api/control-horario/historial | Historial control horario |
| GET | /api/control-horario/exportar | Exportar a Excel |

### Escenarios

- Registrar entrada con GPS → validar si está dentro de geocerca
- Registrar salida → calcular horas trabajadas
- Registrar marcación desde escritorio (control horario interno, solo PC)
- Múltiples entradas y salidas en un mismo día
- Ver dashboard en tiempo real (quién está presente)
- Generar reporte mensual de asistencia
- Calcular balance de horas extras
- Alerta automática de atraso (>08:35)
- Vincular marcajes con documentos oficiales (certificados de asistencia)
- Administrador consulta y calcula automáticamente horas/minutos de todos los usuarios
- Exportar datos completos de control horario a Excel
- Habilitar/deshabilitar control horario selectivamente por usuario

---

## 20. Administración

### Propósito

Gestión centralizada de usuarios, roles, departamentos, configuración del sistema, integraciones externas, auditoría y respaldos. Exclusivo para rol Administrador.

### Pantallas

| Pantalla | Ruta | Descripción |
|----------|------|-------------|
| Usuarios | `/admin/usuarios` | CRUD de usuarios del sistema |
| Roles | `/admin/roles` | Gestión de roles y permisos RBAC |
| Departamentos | `/admin/departamentos` | CRUD de departamentos |
| Configuración | `/admin/configuracion` | Configuración general del organismo |
| Integraciones | `/admin/integraciones` | Configuración de APIs externas |
| Auditoría | `/admin/auditoria` | Log de accesos y actividad |
| Respaldos | `/admin/respaldos` | Programación y gestión de backups |

### API Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET/POST/PUT | `/api/admin/usuarios[/{id}]` | CRUD usuarios |
| PUT | `/api/admin/usuarios/{id}/activar\|desactivar` | Activar/desactivar usuario |
| POST | `/api/admin/usuarios/{id}/reset-password` | Resetear contraseña |
| GET/POST/PUT/DELETE | `/api/admin/roles[/{id}]` | CRUD roles |
| GET/POST/PUT/DELETE | `/api/admin/departamentos[/{id}]` | CRUD departamentos |
| GET/PUT | `/api/admin/configuracion` | Configuración general |
| GET/PUT | `/api/admin/integraciones[/{servicio}]` | Configuración de integraciones |
| GET | `/api/admin/auditoria[/exportar]` | Log de auditoría |
| GET/POST | `/api/admin/respaldos[/{id}/descargar]` | Gestión de backups |

### Permisos

Todas las operaciones requieren rol **Administrador**.

### Reglas de Negocio

- RUT único, formato chileno válido
- No se puede desactivar el último administrador
- No eliminar roles del sistema (Administrador, Usuario, Operador, etc.)
- No eliminar departamento con usuarios asignados
- Auditoría registra: fecha, usuario, acción, IP, user-agent
- Respaldos: programación diaria con retención configurable
- Política de contraseñas configurable (largo, mayúsculas, números, etc.)

---

## Resumen Global

### Estadísticas

| Métrica | Valor |
|---------|-------|
| Módulos | 20 |
| API Endpoints | ~120+ |
| Estados de documento | 8+ |
| Roles de usuario | 6 |
| Integraciones externas | 5 |
| Flujos de documento | 3 (LLEGAN, CIRCULAN, SALEN) |
| Formatos de documento | 10 (REC, PAR, MEM, DES, CIR, INF, OFI, RES, ORD, CAR) |
| Formatos de DTE | 5 (33, 34, 56, 61, 52) |
| Tipos de permisos RRHH | 9 (Vacaciones, Adm, Matrimonio, Nacimiento, Defunción cónyuge/hijo/pariente, Sindical, Horas Extras) |

### Stack

```
Frontend (React 19 SPA) → REST API → Backend (.NET 9) → Base de datos
                                           ↓
                              ClaveÚnica | FirmaGob | SII DTE | DocDigital | Mercado Público
```

### Integraciones Externas

| Servicio | Endpoint | Propósito |
|----------|----------|-----------|
| DocDigital | api.doc.digital.gob.cl | Comunicaciones oficiales |
| ClaveÚnica | accounts.claveunica.gob.cl | Autenticación OIDC |
| FirmaGob | api.firma.digital.gob.cl | Firma electrónica |
| SII | www.sii.cl | Documentos tributarios |
| ChileProveedor | www.chileproveedor.cl | Verificación de proveedores |
| Mercado Público | www.mercadopublico.cl | Órdenes de compra |

### Arquitectura Clean Architecture (.NET 9)

| Capa | Responsabilidad |
|------|---------------|
| Domain | Entities, interfaces, value objects |
| Application | Casos de uso, servicios |
| Infrastructure | EF Core, integraciones externas |
| Api | Controllers REST |

### Requisitos No Funcionales

| Requisito | Valor |
|-----------|-------|
| Tiempo de respuesta | < 3 segundos |
| Disponibilidad | 99.5% uptime |
| Seguridad | TLS 1.3, bcrypt, JWT |
| Escalabilidad | 1000+ usuarios concurrentes |
| Accesibilidad | WCAG 2.1 nivel AA |
| Responsive | Soporte móvil |
| Backup | Respaldo diario automático |
