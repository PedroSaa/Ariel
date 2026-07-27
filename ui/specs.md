# DocFlow Infinity — UI Specification

> Versión 1.0 — Frontend perspective de los 20 módulos del sistema
> Stack: React 19 + Vite + TypeScript + Tailwind CSS + TanStack Query

---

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
13. [Facturas DTE](#13-facturas-dte)
14. [Seguridad y Autenticación](#14-seguridad-y-autenticación)
15. [OIRS](#15-oirs)
16. [Portal Ciudadano](#16-portal-ciudadano)
17. [RRHH](#17-rrhh)
18. [Firma Electrónica](#18-firma-electrónica)
19. [Marcaje de Tiempo](#19-marcaje-de-tiempo)
20. [Administración del Sistema](#20-administración-del-sistema)

---

## Convenciones Transversales

### Estados visuales comunes a todo componente que carga datos:
- **Loading**: `<Spinner>` centrado en el área de contenido. DataGrid muestra skeleton de 5 filas (columnas grises animadas).
- **Empty**: `<AlertToast>` informativo + CTA "Crear primero" o "Limpiar filtros". DataGrid muestra ilustración + mensaje + botón de acción.
- **Error**: `<AlertToast>` con mensaje del backend + botón "Reintentar" (refetch TanStack Query). Si error de red, mensaje genérico + retry automático (3 intentos).
- **Edge cases**: Paginación en página 1 + sin datos, búsqueda sin resultados con sugerencias, fecha inválida bloqueada en Datepicker, submit deshabilitado mientras loading.

### Manejo de formularios (transversal):
- React Hook Form + Zod schemas
- `FormField` molecule: Label + Input + error inline
- Submit button con `isSubmitting` state (deshabilitado + Spinner)
- Cancel / Back button en formularios multi-paso
- Unsaved changes warning al navegar fuera

### Routing patterns:
- React Router v7 con layout routes anidadas
- `ProtectedRoute` por rol (Admin, Usuario, Firmante, etc.)
- Query params para filtros: `?fechaDesde=2024-01-01&fechaHasta=2024-12-31&pagina=1`
- Lazy loading por página (`React.lazy`)

---

## 1. Inbox (Bandeja de Entrada)

### Pantallas
- `/inbox` — Bandeja principal con sub-bandejas y filtros
- `/inbox/:id` — Atajo a detalle de documento desde la bandeja

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `InboxTemplate` | Template | Layout bandeja: FilterPanel arriba + ActionBar + DataGrid |
| `DataGrid` | Organism | Columnas: Correlativo, Fecha, Formato, Nº, Remitente, Destinatario, Estado, T/I/A/R/O/F |
| `FilterPanel` | Organism | Filtros fecha (rango) + text + expandibles |
| `ActionBar` | Organism | Recibir, Derivar, Reenviar, Devolver, Archivar, Anular, Destacar |
| `SearchBar` | Molecule | Búsqueda full-text |
| `Badge` | Atom | Indicadores T/I/A/R/O/F en columnas |
| `BadgeGroup` | Molecule | Grupo de badges por fila |
| `DropdownMenu` | Molecule | Acciones por documento (tres puntos) |
| `Pagination` | Molecule | 50 por página |
| `Datepicker` | Atom | Rango de fechas |
| `AlertToast` | Molecule | Feedback de acciones (recibir, derivar, etc.) |
| `Spinner` | Atom | Loading inicial |
| `TabPanel` | Organism | Navegación entre sub-bandejas |

### Sub-bandejas
| Sub-bandeja | Tab label | Filtro backend implícito |
|------------|-----------|-------------------------|
| Principal | Principal | documentos del usuario |
| DocDigital | DocDigital Gob. | origen = DocDigital |
| Email | Email | origen = Email |
| Facturas | Facturas DTE | tipo = DTE |
| Órdenes Compra | Órdenes Compra | tipo = OC |

### Estados visuales
- **Loading**: Skeleton DataGrid con 5 filas + Spinner en FilterPanel.
- **Empty**: "No hay documentos pendientes en esta bandeja" + botón "Ir a Registro".
- **Error**: Toast "Error al cargar bandeja" + botón Reintentar.
- **Sub-bandeja sin documentos**: Mostrar estado vacío específico por tab.
- **Acción fallida**: Toast rojo "No se pudo {acción}. Intente nuevamente."

### Interacciones
- Click en fila → navega a `/documentos/:id` (Detalle de Documento)
- Click en badge T → abre modal con tareas del documento
- Click en badge A → abre DrawerPanel con lista de adjuntos
- Click en badge O → abre DrawerPanel con observaciones
- Click en badge R → abre DrawerPanel con referencias
- Selección múltiple con checkboxes → ActionBar se activa con acciones masivas
- Botón `[+]` expande/collapse filtros adicionales con animación
- Enter en SearchBar → ejecuta búsqueda full-text
- Tabs cambian sub-bandeja sin recargar (filtro origen cambia)
- Ordenamiento por columnas (click en header)

### Formularios
- **Filtros iniciales** (siempre visibles):
  - Fecha desde: `Datepicker`, required, default = hoy - 30 días
  - Fecha hasta: `Datepicker`, required, default = hoy
  - Texto libre: `Input`, optional, placeholder "Buscar en materia, número..."
- **Filtros adicionales** (expandibles):
  - Formato: `Select`, optional
  - Número: `Input`, optional
  - Correlativo: `Input (number)`, optional
  - Materia: `Input`, optional
  - Destino Interno: `Input`, optional

### Routing
```
/inbox
  ?fechaDesde=ISO&fechaHasta=ISO&texto=string&formato=string
  &numero=string&correlativo=number&materia=string&destino=string
  &subBandeja=principal|docdigital|email|facturas|oc
  &pagina=1&orden=fecha&dir=desc
```

---

## 2. Registro de Documentos

### Pantallas
- `/documentos/nuevo` — Formulario de registro (3 flujos: LLEGAN, CIRCULAN, SALEN)
- `FormTemplate` con Stepper (paso 1: tipo, paso 2: campos, paso 3: adjuntos/referencias)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `FormTemplate` | Template | Layout formulario con header + contenido + action bar |
| `DocumentForm` | Organism | Formulario dinámico según flujo seleccionado |
| `Stepper` | Organism | 3 pasos: Tipo → Datos → Adjuntos/Referencias |
| `FormField` | Molecule | Campos del formulario con validación |
| `Select` | Atom | Formato, Departamento, Prioridad, etc. |
| `Input` | Atom | Texto, número |
| `Datepicker` | Atom | Fechas |
| `FileUploader` | Molecule | Adjuntos drag & drop |
| `RichTextEditor` | Molecule | Observaciones |
| `DropdownMenu` | Molecule | Búsqueda de remitente/destinatario |
| `AlertToast` | Molecule | Feedback de creación |
| `Spinner` | Atom | Loading en submit |
| `ModalDialog` | Organism | Confirmación de cancelación con datos sin guardar |

### Estados visuales
- **Loading**: Stepper + skeleton de campos mientras carga tipos de documento.
- **Empty**: No aplica (formulario de creación siempre tiene contenido).
- **Error**: Toast "Error al registrar documento" + botón Reintentar. Campos inválidos marcados en rojo.
- **Edge cases**: Remitente externo sin RUT válido, formato no disponible, documento online sin plantilla.

### Interacciones
- Selección de flujo (LLEGAN/CIRCULAN/SALEN) → formulario se reconfigura dinámicamente
- Auto-complete de remitente (búsqueda en usuarios/departamentos)
- Drag & drop de archivos en FileUploader
- Botón "Guardar Borrador" guarda sin completar todos los campos
- Botón "Registrar" valida todo y crea
- Cancelar → ModalDialog "¿Descartar cambios?"
- Transición de Stepper: paso completado → check verde, puede ir atrás/editando
- Número y fecha auto-generados son readonly (back-end los asigna)

### Formularios

**LLEGAN (REC, PAR):**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Formato | `Select` | ✅ | REC o PAR |
| Número Documento | `Input` | ✅ | máximo 50 chars |
| Fecha Documento | `Datepicker` | ✅ | no futuro |
| Remitente | `Input` | ✅ | máximo 200 chars |
| Destinatario Interno | `Select` | ✅ | usuario del sistema |
| Código Cite | `Input` | ❌ | máximo 50 chars |
| Fecha Cite | `Datepicker` | ❌ | - |
| Materia | `Input` | ✅ | máximo 500 chars |
| Fecha Vencimiento | `Datepicker` | ❌ | > fecha documento |
| Tareas | `Input[]` | ❌ | lista de strings |
| Referencias | `Select[]` | ❌ | búsqueda de documentos |
| Adjuntos | `FileUploader` | ❌ | max 10MB c/u, total 50MB |
| Observaciones | `RichTextEditor` | ❌ | - |

**CIRCULAN (MEM, DES, CIR, INF):**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Formato | `Select` | ✅ | MEM, DES, CIR, INF |
| Número | `Input (readonly)` | auto | backend asigna |
| Fecha | `Datepicker (readonly)` | auto | fecha actual |
| Destinatario Interno | `Select` | ✅ | usuario/departamento |
| Materia | `Input` | ✅ | máximo 500 chars |
| Tareas | `Input[]` | ❌ | - |
| Referencias | `Select[]` | ❌ | - |
| Adjuntos | `FileUploader` | ❌ | - |
| Observaciones | `RichTextEditor` | ❌ | - |

**SALEN (OFI, RES, ORD, CAR):**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Formato | `Select` | ✅ | OFI, RES, ORD, CAR |
| Número | `Input (readonly)` | auto | backend asigna |
| Fecha | `Datepicker (readonly)` | auto | fecha actual |
| Destinatario Externo | `Input` | ✅ | máximo 200 chars |
| Destinatario Interno | `Select` | ✅ | usuario del sistema |
| Código Cite | `Input` | ❌ | máximo 50 |
| Fecha Cite | `Datepicker` | ❌ | - |
| Materia | `Input` | ✅ | máximo 500 chars |
| Fecha Vencimiento | `Datepicker` | ❌ | > fecha documento |
| Tareas | `Input[]` | ❌ | - |
| Referencias | `Select[]` | ❌ | - |
| Adjuntos | `FileUploader` | ❌ | - |
| Observaciones | `RichTextEditor` | ❌ | - |

### Routing
```
/documentos/nuevo
  ?flujo=llegan|circulan|salen
  (selección de flujo se mantiene como query param)
```

---

## 3. Consulta de Documentos

### Pantallas
- `/documentos` — Búsqueda avanzada con filtros + grilla de resultados

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `FilterPanel` | Organism | 10 filtros desplegados |
| `DataGrid` | Organism | Columnas: Correlativo, Fecha ingreso, Formato, Nº, Remitente, Destinatario, Estado, Fecha doc |
| `SearchBar` | Molecule | Búsqueda en materia (full-text) |
| `DropdownMenu` | Molecule | Exportar (Excel / PDF) |
| `Pagination` | Molecule | 50 por página |
| `Datepicker` | Atom | Rango de fechas |
| `AlertToast` | Molecule | Feedback de exportación |
| `Spinner` | Atom | Loading |
| `Button` | Atom | Buscar, Exportar, Limpiar |

### Estados visuales
- **Loading**: DataGrid skeleton al hacer submit de búsqueda.
- **Empty**: "No se encontraron documentos con los filtros aplicados" + botón "Limpiar filtros".
- **Error**: Toast "Error en la búsqueda" + retry.
- **Edge cases**: Muy pocos resultados (1-3), fecha desde > fecha hasta (deshabilitar submit), exportación en progreso (deshabilitar botón Exportar).

### Interacciones
- Click "Buscar" o Enter → ejecuta GET con query params
- Click "Limpiar" → todos los filtros vuelven a default
- Ordenamiento por columna (asc/desc cíclico)
- Click en fila → navega a `/documentos/:id`
- Exportar → DropdownMenu con opciones "Excel (.xlsx)" y "PDF"
- Exportar Excel → descarga inmediata; PDF → modal con preview antes de descargar
- Paginación → actualiza query param `pagina`

### Formularios
| Campo | Tipo | Req | Default |
|-------|------|-----|---------|
| Fecha desde | `Datepicker` | ❌ | - |
| Fecha hasta | `Datepicker` | ❌ | - |
| Formato | `Select` | ❌ | - |
| Número | `Input` | ❌ | - |
| Correlativo | `Input (number)` | ❌ | - |
| Remitente | `Input` | ❌ | - |
| Destinatario | `Input` | ❌ | - |
| Materia | `Input` | ❌ | - |
| Estado | `Select` | ❌ | - |
| Departamento | `Select` | ❌ | - |

### Routing
```
/documentos
  ?fechaDesde=ISO&fechaHasta=ISO&formato=string&numero=string
  &correlativo=number&remitente=string&destinatario=string
  &materia=string&estado=string&departamento=string
  &pagina=1&orden=fecha&dir=desc
```

---

## 4. Expedientes

### Pantallas
- `/expedientes` — Lista de expedientes
- `/expedientes/nuevo` — Crear expediente
- `/expedientes/:id` — Detalle de expediente con pestañas
- `/expedientes/:id/editar` — Editar expediente

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `DataGrid` | Organism | Lista de expedientes |
| `TabPanel` | Organism | Pestañas: Resumen, Documentos, Tareas, Derivaciones, Bitácora, Historial, Carpetas, Adjuntos, Referencias |
| `TreeView` | Organism | Documentos agrupados por carpeta/hito |
| `Timeline` | Organism | Bitácora e historial cronológico |
| `DocumentCard` | Organism | Card de expediente en listado |
| `FileUploader` | Molecule | Adjuntos drag & drop |
| `ModalDialog` | Organism | Confirmaciones, creación de tareas/hitos |
| `DrawerPanel` | Organism | Detalle rápido de documento vinculado |
| `Stepper` | Organism | Creación de expediente |
| `Badge` | Atom | Estado del expediente |
| `Pagination` | Molecule | 20 por página |

### Sub-pantallas (tabs en detalle)
- **Resumen**: nombre, descripción, estado, fecha, creador, total docs, total tareas, accesos rápidos
- **Documentos**: DataGrid de documentos vinculados + TreeView por carpeta/hito + botón Vincular
- **Tareas**: DataGrid de tareas con filtros por estado/asignado + botón Nueva Tarea
- **Derivaciones**: Timeline de derivaciones + filtros
- **Bitácora**: Timeline con acciones (creación, derivación, recepción, cambio estado, tareas, adjuntos)
- **Historial**: Tabla cronológica: fecha, usuario, acción, campo, valorAnterior, valorNuevo
- **Carpetas/Hitos**: Lista de carpetas como cards expandibles con documentos anidados en TreeView
- **Adjuntos**: FileUploader + lista de archivos con acciones descargar/eliminar
- **Referencias**: Tabla con expedienteRef, tipoRef, descripción, fecha + botón Agregar

### Estados visuales
- **Loading**: Skeleton tabs (contenido cambia por pestaña).
- **Empty por tab**: "No hay {tareas/documentos/adjuntos/referencias} en este expediente" + CTA.
- **Error**: Toast por pestaña fallida.
- **Edge cases**: Expediente sin documentos, TreeView con 1 solo nodo, bitácora vacía.

### Interacciones
- Click en fila de lista → navega a `/expedientes/:id`
- Click en TreeView nodo → expande/collapse, click en doc → DrawerPanel o navegar
- Drag & drop documentos desde TreeView a carpetas
- Crear hito → ModalDialog con nombre + descripción + fecha
- Marcar hito completado → Toggle con confirmación
- Compartir expediente → ModalDialog con búsqueda de usuario
- Vincular documento → ModalDialog con SearchBar de documentos
- Tarea: drag & drop para reordenar prioridad

### Formularios

**Crear/Editar Expediente:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Nombre | `Input` | ✅ | máximo 200 chars |
| Descripción | `Input (textarea)` | ❌ | máximo 1000 chars |
| Estado | `Select` | ✅ | Pendiente (default), Proceso, Cerrado |

**Nueva Tarea:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Título | `Input` | ✅ | máximo 200 chars |
| Descripción | `Input (textarea)` | ❌ | máximo 1000 chars |
| Asignado a | `Select` | ✅ | usuario del sistema |
| Estado | `Select` | ❌ | Pendiente (default) |
| Fecha límite | `Datepicker` | ❌ | > hoy |
| Prioridad | `Select` | ❌ | Baja, Media (default), Alta |

### Routing
```
/expedientes
/expedientes/nuevo
/expedientes/:id
/expedientes/:id/editar
/expedientes?pagina=1&orden=fecha&dir=desc&estado=string
```

---

## 5. Detalle de Documento

### Pantallas
- `/documentos/:id` — Vista completa con pestañas

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `DocDetailTemplate` | Template | Layout con tabs y contenido |
| `TabPanel` | Organism | 7 pestañas: Detalle, Tareas, Adjuntos, Observaciones, Referencias, Historial, Doc Online |
| `DataGrid` | Organism | Tareas, referencias |
| `Timeline` | Organism | Historial de cambios |
| `FileUploader` | Molecule | Adjuntos drag & drop |
| `RichTextEditor` | Molecule | Observaciones |
| `DrawerPanel` | Organism | Preview de adjuntos |
| `ModalDialog` | Organism | Confirmaciones (eliminar, cambiar estado) |
| `DropdownMenu` | Molecule | Acciones por adjunto |
| `Badge` | Atom | Indicadores T/I/A/R/O/F |
| `BadgeGroup` | Molecule | Grupo de badges |
| `ActionBar` | Organism | Cambiar estado, Derivar, Archivar |
| `Breadcrumb` | Molecule | Documento > {correlativo} |
| `AlertToast` | Molecule | Feedback |

### Pestañas y contenido

**Detalle:** Campos en formato tabla 2-columnas (label + valor):
- Formato, Estado, Correlativo, Número, Categoría, Subcategoría, Prioridad, Depto. originador, Clasificación
- Destinos, Destinos internos, Origen/Destinos
- Fechas: origen, ingreso, recepción, envío, expiración
- Formas de envío: medio, nombre, RUT, responsable
- Botón "Cambiar responsable" → ModalDialog con búsqueda de usuario

**Tareas:** DataGrid (título, asignado, estado, fecha límite, prioridad) + botón "Nueva Tarea"
- Click en tarea → DrawerPanel con detalle + nota de completación + documento de respuesta

**Adjuntos:** FileUploader + lista con nombre, tamaño, tipo MIME, fecha, usuario
- Acciones por adjunto: Descargar, Eliminar (con confirmación), Previsualizar (DrawerPanel con PDF viewer o imagen)

**Observaciones:** Lista cronológica inversa + FormField para nueva observación + Select de tipo (pública/privada/interna) + filtro por tipo
- Editar/eliminar solo observaciones propias

**Referencias:** Tabla (documentoRef, tipo, descripción, fecha) + botón "Agregar referencia"
- Tipo: Select (Relacionado/Deriva de/Deriva a)
- Documento: SearchBar que busca por correlativo o materia
- Referencias inversas: sección abajo "Documentos que referencian este"

**Historial:** Timeline + filtros por tipo de acción y usuario + botón Exportar

**Doc Online:** Ver [Módulo 6 - Documento Online](#6-documento-online)

### Estados visuales
- **Loading**: Skeleton del DocDetailTemplate (placeholder de tabs).
- **Empty por tab**: Mensaje contextual.
- **Error por tab**: Toast + retry independiente por pestaña.
- **Edge cases**: Documento sin adjuntos, sin tareas, sin referencias.

### Interacciones
- Navegación entre tabs mantiene scroll position
- Drag & drop en FileUploader con zona resaltada
- Click en referencia → navega a `/documentos/:idReferencia`
- Editar observación: inline editing con confirmación (Enter guarda, Escape cancela)
- Eliminar adjunto: ModalDialog "¿Eliminar {nombre}?"
- Exportar historial: DropdownMenu con Excel/PDF

### Formularios

**Nueva Tarea:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Título | `Input` | ✅ | máximo 200 |
| Descripción | `textarea` | ❌ | máximo 1000 |
| Asignado a | `Select` | ✅ | usuario del sistema |
| Fecha límite | `Datepicker` | ❌ | > hoy |
| Prioridad | `Select` | ❌ | Baja, Media, Alta |

**Nueva Observación:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Contenido | `RichTextEditor` | ✅ | máximo 2000 chars |
| Tipo | `Select` | ✅ | Pública (default), Privada, Interna |

**Agregar Referencia:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Documento | `SearchBar` | ✅ | seleccionar de resultados |
| Tipo | `Select` | ✅ | Relacionado, Deriva de, Deriva a |
| Descripción | `Input` | ❌ | máximo 500 chars |

### Routing
```
/documentos/:id
  ?tab=detalle|tareas|adjuntos|observaciones|referencias|historial|doconline
```

---

## 6. Documento Online

### Pantallas
- Incluida como pestaña en `/documentos/:id?tab=doconline`
- Modal de edición a pantalla completa

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `RichTextEditor` (o ACEOFFIX embed) | Molecule | Editor .docx en navegador |
| `DrawerPanel` | Organism | Historial de versiones |
| `ModalDialog` | Organism | Confirmar guardar, exportar |
| `DropdownMenu` | Molecule | Exportar (PDF), Versiones |
| `Spinner` | Atom | Carga de plantilla |
| `AlertToast` | Molecule | Feedback guardado/error |
| `Breadcrumb` | Molecule | Documento > {correlativo} > Documento Online |
| `Timeline` | Organism | Historial de versiones |

### Estados visuales
- **Loading**: Spinner + "Cargando plantilla..." mientras se descarga el .docx.
- **Empty (sin plantilla)**: Editor en blanco + warning amarillo "No hay plantilla asociada a este formato. Se iniciará un documento en blanco."
- **Error plantilla**: Toast "Error al cargar plantilla" + editor en blanco.
- **Read-only**: Todos los controles de edición deshabilitados + badge "Solo lectura" si el usuario no tiene permisos.

### Interacciones
- Carga automática de plantilla según Formato al abrir la pestaña
- Edición WYSIWYG (negrita, cursiva, tablas, imágenes, listas)
- Ctrl+S o botón Guardar → persistencia vía API
- Botón "Exportar PDF" → genera PDF y descarga
- Botón "Vista previa impresión" → abre print dialog del navegador
- Botón "Insertar campo dinámico" → DropdownMenu con lista de campos (fecha, número, correlativo, materia)
- Historial de versiones → DrawerPanel con Timeline + botón Restaurar versión (con confirmación)
- Auto-guardar como adjunto al guardar

### Formularios
| Campo | Tipo | Req | Notas |
|-------|------|-----|-------|
| Contenido | `RichTextEditor` | N/A | Editor WYSIWYG |
| Estado | `Badge` | read-only | Borrador / Guardado / Firmado |

### Routing
```
/documentos/:id?tab=doconline
```

---

## 7. Despacho y Derivación

### Pantallas
- Modal integrado en Inbox y Detalle de Documento
- `/despachos` — Tracking de movimientos (opcional, puede ser sección dentro de Detalle > Historial)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `ModalDialog` | Organism | Diálogo de derivación: seleccionar destino + observación |
| `ActionBar` | Organism | Botones: Derivar, Recibir, Reenviar, Devolver, Archivar, Anular |
| `DropdownMenu` | Molecule | Selección de flujo especializado |
| `Timeline` | Organism | Tracking de movimientos |
| `Stepper` | Organism | Visualización del flujo actual (paso en el que está) |
| `AlertToast` | Molecule | Feedback de acciones |
| `Select` | Atom | Usuario / Departamento destino |
| `Input (textarea)` | Atom | Observación al derivar |
| `Badge` | Atom | Estado actual destacado |

### Estados visuales
- **Loading**: Spinner en botón de acción mientras se procesa.
- **Empty**: No aplica (acciones sobre documentos existentes).
- **Error**: Toast "Error al {acción}. Intente nuevamente." + retry.
- **Edge cases**: Derivar a usuario sin permisos, documento ya recibido, documento en estado que no permite la acción.

### Interacciones
- Click "Derivar" → ModalDialog con:
  - Select de destino (Usuario / Departamento, con búsqueda)
  - Select de tipo (Derivación simple / Paralela / Con observación)
  - Input opcional de observación
  - Botón Confirmar
- Click "Recibir" → confirmación instantánea, feedback toast
- Click "Reenviar" → mismo modal que Derivar pero label "Reenviar"
- Click "Devolver" → ModalDialog con observación requerida
- Flujos especializados: al derivar, si el documento coincide con un flujo, auto-asigna siguiente paso
- Tracking: Stepper visual (CREAR → DERIVAR → RECIBIR → FIRMAR → OPARTES → DESPACHO) con paso actual resaltado

### Formularios

**Modal Derivar:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Destino | `Select` | ✅ | usuario o departamento |
| Tipo | `Select` | ✅ | Simple, Paralela, Con observación |
| Observación | `Input (textarea)` | ❌ | máximo 500 chars (requerido para Devolver) |

### Routing
```
Modal integrado — sin ruta separada
/despachos (tracking global, opcional)
```

---

## 8. Archivadores y Carpetas

### Pantallas
- `/archivadores` — Lista de archivadores con filtros
- `/archivadores/nuevo` — Crear archivador
- `/archivadores/:id` — Detalle de archivador (contenido + préstamos)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `DataGrid` | Organism | Lista de archivadores con columnas: Año, Mes, Caja/Kardex, Descripción, Estado |
| `FilterPanel` | Organism | Filtros por año, mes, caja, estado |
| `ModalDialog` | Organism | Registrar préstamo, devolución |
| `DropdownMenu` | Molecule | Exportar inventario (Excel/PDF) |
| `Pagination` | Molecule | 20 por página |
| `Datepicker` | Atom | Fechas de préstamo |
| `Select` | Atom | Mes, Estado |
| `Input` | Atom | Año, Caja, Descripción |
| `Badge` | Atom | Estado del archivador |
| `AlertToast` | Molecule | Feedback |

### Estados visuales
- **Loading**: DataGrid skeleton.
- **Empty**: "No hay archivadores registrados" + botón "Crear primer archivador".
- **Error**: Toast "Error al cargar archivadores" + retry.
- **Edge cases**: Archivador sin documentos en contenido, préstamo vencido (>30 días) con badge rojo.

### Interacciones
- Click en fila → navega a `/archivadores/:id` con detalle
- Click "Registrar Préstamo" → ModalDialog con Select de usuario + fecha
- Click "Registrar Devolución" → ModalDialog de confirmación, cambia estado
- Búsqueda por descripción en filtros
- Exportar inventario → DropdownMenu (Excel/PDF)
- Préstamo vencido: Badge rojo "Vencido" + tooltip con días de atraso

### Formularios

**Crear/Editar Archivador:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Año | `Input (number)` | ✅ | 1900-2100 |
| Mes | `Select` | ✅ | Enero-Diciembre |
| Caja/Kardex | `Input (number)` | ✅ | positivo |
| Descripción | `Input (textarea)` | ❌ | máximo 500 chars |

**Registrar Préstamo:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Usuario | `Select` | ✅ | usuario del sistema |
| Fecha préstamo | `Datepicker` | ✅ | default hoy |
| Observación | `Input` | ❌ | máximo 300 chars |

### Routing
```
/archivadores
  ?anio=number&mes=number&caja=number&estado=string
/archivadores/nuevo
/archivadores/:id
```

---

## 9. Reportes

### Pantallas
- `/reportes` — Generador de reportes con selector de tipo + filtros + preview + exportación

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `FilterPanel` | Organism | Filtros configurables según tipo de reporte |
| `DataGrid` | Organism | Resultados del reporte en pantalla |
| `TabPanel` | Organism | Tipos de reporte (Correlativos, Fechas, Despacho, Diario/Mensual, No recibidos) |
| `DropdownMenu` | Molecule | Exportar (Excel/PDF) |
| `Datepicker` | Atom | Rango de fechas |
| `Select` | Atom | Formato, Departamento |
| `Input` | Atom | Correlativo inicio/fin |
| `Spinner` | Atom | Generando reporte |
| `AlertToast` | Molecule | Feedback de generación/exportación |
| `Button` | Atom | Generar, Exportar, Programar |
| `ModalDialog` | Organism | Programar reporte automático |

### Estados visuales
- **Loading**: Spinner grande con "Generando reporte..." más de 3s mostrar barra de progreso.
- **Empty (sin generar)**: Estado inicial con filtros default + botón "Generar" prominent.
- **Empty (sin resultados)**: "No hay datos para los filtros seleccionados" + botón "Ajustar filtros".
- **Error**: Toast "Error al generar reporte" + retry.
- **Edge cases**: Fechas sin datos, correlativo inicio > fin, exportación de reporte vacío.

### Interacciones
- Selección de tipo de reporte → filtros se reconfiguran
- Click "Generar" → fetch a API, muestra DataGrid con resultados
- Gráficos estadísticos: toggle Tabla / Gráfico (barra/torta con Chart.js o Recharts)
- Exportar Excel/PDF → descarga directa
- Programar reporte → ModalDialog: frecuencia (diario/mensual), destinatarios email, hora de envío
- Historial de reportes: DrawerPanel o sección inferior con Timeline de generaciones previas

### Formularios

**Filtros por tipo de reporte:**
| Tipo | Campos |
|------|--------|
| Por correlativos | Correlativo inicio (req), Correlativo fin (req) |
| Por rango de fechas | Fecha inicio (req), Fecha fin (req), Formato (opt), Departamento (opt) |
| Despacho interno | Fecha inicio (req), Fecha fin (req), Departamento (req) |
| Diario/Mensual | Mes (req), Año (req), Departamento (req), Formato (opt) |
| No recibidos | Fecha inicio (req), Fecha fin (req), Departamento (opt) |

**Programar reporte:**
| Campo | Tipo | Req |
|-------|------|-----|
| Frecuencia | `Select` | ✅: Diario, Semanal, Mensual |
| Destinatarios email | `Input[]` | ✅: lista de emails |
| Hora envío | `Timepicker` | ✅ |
| Formato | `Select` | ✅: Excel, PDF, Ambos |

### Routing
```
/reportes
  ?tipo=correlativos|fechas|despacho|diario|no-recibidos
  &fechaInicio=ISO&fechaFin=ISO&formato=string&departamento=string
  &correlativoInicio=number&correlativoFin=number
```

---

## 10. Proveedores

### Pantallas
- `/proveedores` — Lista de proveedores
- `/proveedores/nuevo` — Registrar proveedor
- `/proveedores/:id` — Detalle + historial de transacciones
- `/proveedores/:id/editar` — Editar proveedor

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `DataGrid` | Organism | Lista de proveedores con columnas: RUT, Nombre, Giro, Estado |
| `FilterPanel` | Organism | Búsqueda por nombre, RUT, giro, estado |
| `ModalDialog` | Organism | Confirmar activar/desactivar |
| `Pagination` | Molecule | 20 por página |
| `Input` | Atom | RUT (con formato automático XX.XXX.XXX-X), nombre, giro |
| `Select` | Atom | Estado (Activo/Inactivo) |
| `Badge` | Atom | Estado del proveedor |
| `AlertToast` | Molecule | Feedback |
| `Spinner` | Atom | Loading verificación ChileProveedor |
| `Timeline` | Organism | Historial de transacciones |

### Estados visuales
- **Loading**: DataGrid skeleton.
- **Empty**: "No hay proveedores registrados" + botón "Registrar primer proveedor".
- **Error**: Toast "Error al cargar proveedores" + retry.
- **Edge cases**: RUT duplicado (error del backend mostrado en toast), RUT inválido (validación en frontend), verificación ChileProveedor fallida (warning + permitir guardar igual).

### Interacciones
- Input RUT con auto-formato (puntos y guion) + validación de dígito verificador
- Click "Verificar ChileProveedor" → Spinner + auto-completa nombre, giro, dirección si existe
- Activar/Desactivar → ModalDialog de confirmación "¿Está seguro?"
- Click en fila → `/proveedores/:id` con detalle + historial de transacciones
- Historial: Timeline con facturas, órdenes de compra, documentos vinculados

### Formularios

**Registrar/Editar Proveedor:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| RUT | `Input` | ✅ | XX.XXX.XXX-X, DV válido, único |
| Nombre (Razón Social) | `Input` | ✅ | máximo 200 chars |
| Giro | `Input` | ❌ | máximo 200 chars |
| Dirección | `Input` | ❌ | máximo 300 chars |
| Teléfono | `Input` | ❌ | formato teléfono |
| Email | `Input` | ❌ | formato email |
| Contacto | `Input` | ❌ | máximo 100 chars |
| Estado | `Select` | ❌ | Activo (default), Inactivo |

### Routing
```
/proveedores
  ?nombre=string&rut=string&giro=string&estado=activo|inactivo&pagina=1
/proveedores/nuevo
/proveedores/:id
/proveedores/:id/editar
```

---

## 11. DocDigital (Gobierno Digital)

### Pantallas
- `/docdigital` — Bandeja de documentos DocDigital (sub-bandeja del Inbox)
- Modal de registro de documentos DocDigital en DocFlow

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `InboxTemplate` | Template | Bandeja filtrada por origen=DocDigital |
| `DataGrid` | Organism | Documentos con columnas + tracking de estado DocDigital |
| `ActionBar` | Organism | Registrar en DocFlow, Enviar a DocDigital |
| `ModalDialog` | Organism | Confirmar registro, confirmar envío |
| `Badge` | Atom | Estado tracking: Pendiente, Entregado, Lectura, Archivado |
| `AlertToast` | Molecule | Feedback de acciones |
| `Spinner` | Atom | Sincronizando con DocDigital |
| `FilterPanel` | Organism | Filtros por fecha, estado tracking |

### Estados visuales
- **Loading**: Skeleton con "Sincronizando con DocDigital...".
- **Empty**: "No hay documentos pendientes en DocDigital".
- **Error DocDigital**: Toast "Error de conexión con DocDigital (401)" si falla autenticación.
- **Error registro duplicado**: Toast "Este documento ya fue registrado en DocFlow".
- **Envío sin firma**: ModalDialog bloqueante "El documento debe estar firmado antes de enviar a DocDigital".

### Interacciones
- Selección múltiple de documentos → "Registrar en DocFlow" registra todos
- Click "Enviar a DocDigital" → valida que documento esté firmado, luego ModalDialog de confirmación
- Polling manual: botón "Sincronizar ahora" que fuerza fetch
- Badge de tracking cambia según estado en DocDigital
- Click en documento → navega a `/documentos/:id` si ya registrado

### Formularios
No hay formularios independientes. Las acciones son modales de confirmación.

### Routing
```
/docdigital (o /inbox?subBandeja=docdigital)
```

---

## 12. Email Corporativo

### Pantallas
- `/email/config` — Configuración de cuentas IMAP/POP3/SMTP
- `/email` — Bandeja de documentos recibidos por email (sub-bandeja del Inbox)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `InboxTemplate` | Template | Bandeja origen=Email |
| `DataGrid` | Organism | Emails convertidos a documentos |
| `FilterPanel` | Organism | Filtros por remitente, asunto, fecha |
| `ModalDialog` | Organism | Configurar cuenta (servidor, puerto, credenciales) |
| `FormField` | Molecule | Campos de configuración |
| `Select` | Atom | Protocolo (IMAP/POP3), Proveedor (Gmail, Office 365) |
| `Input` | Atom | Servidor, Puerto, Usuario, Password |
| `Toggle` | Atom | Habilitar/deshabilitar polling |
| `Input (number)` | Atom | Intervalo de polling (minutos) |
| `AlertToast` | Molecule | Feedback de conexión |
| `Spinner` | Atom | Probando conexión |

### Estados visuales
- **Loading (config)**: Spinner "Probando conexión..." al hacer clic en "Probar conexión".
- **Empty (bandeja)**: "No hay correos electrónicos convertidos a documentos".
- **Error conexión**: Toast rojo "No se pudo conectar al servidor IMAP. Verifique las credenciales."
- **Error polling**: Badge amarillo en configuración "Último polling falló" + tooltip.

### Interacciones
- Configurar cuenta: formulario con campos de servidor + botón "Probar conexión"
- Polling: Toggle para activar/desactivar + Input de intervalo en minutos
- Reglas de clasificación: lista de reglas (dominio → formato, asunto → tipo) con add/remove
- Click en email convertido → navega a `/documentos/:id`

### Formularios

**Configurar Cuenta Email:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Proveedor | `Select` | ❌ | Gmail, Office 365, Otro |
| Protocolo | `Select` | ✅ | IMAP, POP3 |
| Servidor | `Input` | ✅ | hostname válido |
| Puerto | `Input (number)` | ✅ | 993 (IMAP), 995 (POP3), 587 (SMTP) |
| Usuario | `Input` | ✅ | formato email |
| Password | `Input (password)` | ✅ | - |
| Usar SSL | `Toggle` | ✅ | default=true |
| Polling activo | `Toggle` | ❌ | default=false |
| Intervalo polling | `Input (number)` | ❌ | default=15, min=5 |
| SMTP Servidor | `Input` | ❌ | si se requiere envío |
| SMTP Puerto | `Input (number)` | ❌ | 587 |
| SMTP Usuario | `Input` | ❌ | - |
| SMTP Password | `Input (password)` | ❌ | - |

**Regla de Clasificación:**
| Campo | Tipo | Req |
|-------|------|-----|
| Campo | `Select` | ✅: Remitente, Asunto |
| Patrón | `Input` | ✅ |
| Clasificar como | `Select` | ✅: Formato de documento (REC, MEM, etc.) |

### Routing
```
/email/config
/email (o /inbox?subBandeja=email)
```

---

## 13. Facturas DTE

### Pantallas
- `/facturas` — Bandeja de facturas con sub-bandejas
- `/facturas/:id` — Detalle de factura DTE

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `InboxTemplate` | Template | Bandeja filtrada por tipo DTE |
| `DataGrid` | Organism | Facturas con columnas: Folio, RUT, Proveedor, Monto, Fecha, Estado validación |
| `TabPanel` | Organism | Sub-bandejas: Pendientes, Aprobadas, Pagadas, Rechazadas |
| `ActionBar` | Organism | Validar, Aprobar, Rechazar, Pagar |
| `ModalDialog` | Organism | Confirmar acciones, vincular a expediente |
| `Badge` | Atom | Estado DTE (tipo 33, 34, 56, 61, 52) |
| `BadgeGroup` | Molecule | Badge tipo + badge estado validación |
| `Timeline` | Organism | Workflow: Recepción → Validación → Revisión → Aprobación → Pago |
| `AlertToast` | Molecule | Feedback |
| `Spinner` | Atom | Validando timbre |

### Estados visuales
- **Loading**: DataGrid skeleton + "Sincronizando SII...".
- **Empty por sub-bandeja**: "No hay facturas {pendientes/aprobadas/pagadas/rechazadas}".
- **Error validación timbre**: Badge rojo "Timbre inválido" + tooltip con detalle.
- **Error SII**: Toast "Error al sincronizar con SII".
- **Edge cases**: Factura sin XML (solo PDF cargado por proveedor), factura duplicada.

### Interacciones
- Navegación entre sub-bandejas por tabs
- Click "Validar" → Spinner + badge cambia a "Validando..." → resultado (válido/inválido)
- Click "Aprobar" → ModalDialog de confirmación
- Click "Rechazar" → ModalDialog con motivo requerido
- Click "Pagar" → ModalDialog con fecha de pago + comprobante
- Vincular a expediente/contrato → ModalDialog con SearchBar
- Click en fila → `/facturas/:id` con detalle (XML extraído + datos + workflow timeline)

### Formularios

**Rechazar Factura:**
| Campo | Tipo | Req |
|-------|------|-----|
| Motivo | `Select` | ✅: Error datos, Timbre inválido, Proveedor no válido, Otro |
| Comentario | `Input (textarea)` | ❌ |

**Registrar Pago:**
| Campo | Tipo | Req |
|-------|------|-----|
| Fecha pago | `Datepicker` | ✅, default hoy |
| Monto pagado | `Input (number)` | ✅, default = monto factura |
| Comprobante | `FileUploader` | ❌ |
| Notas | `Input` | ❌ |

### Routing
```
/facturas
  ?subBandeja=pendientes|aprobadas|pagadas|rechazadas&pagina=1
/facturas/:id
```

---

## 14. Seguridad y Autenticación

### Pantallas
- `/login` — Login con formulario + botón ClaveÚnica + MFA
- `/logout` — Logout (redirige a login)
- `/admin/usuarios` — Gestión de usuarios (solo Admin)
- `/admin/usuarios/nuevo` — Crear usuario
- `/admin/usuarios/:id` — Editar usuario
- `/admin/roles` — Gestión de roles y permisos
- `/perfil` — Perfil del usuario actual
- `/perfil/mfa` — Configurar MFA

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `AuthLayout` | Template | Layout de login (centrado, sin sidebar) |
| `AppLayout` | Template | Layout autenticado con Header + Sidebar |
| `Header` | Organism | Avatar + nombre + dropdown perfil/logout |
| `Sidebar` | Organism | Menú de módulos según rol |
| `DataGrid` | Organism | Lista de usuarios |
| `ModalDialog` | Organism | Confirmar acciones admin |
| `FormField` | Molecule | Campos de formulario |
| `Input` | Atom | Usuario, password |
| `Toggle` | Atom | Habilitar/deshabilitar usuario, MFA |
| `Badge` | Atom | Rol del usuario |
| `AlertToast` | Molecule | Feedback login/logout/acciones |
| `Spinner` | Atom | Loading |
| `QR Code` (lib externa) | - | Código QR para TOTP |

### Estados visuales
- **Login loading**: Spinner en botón + "Iniciando sesión...".
- **Login error**: Toast rojo "Credenciales inválidas" o "Cuenta bloqueada (5 intentos)".
- **MFA requerido**: Input de código TOTP de 6 dígitos (pantalla adicional en el flujo de login).
- **MFA config**: QR code grande + instrucciones + input de verificación.
- **403**: Página o componente bloqueado con mensaje "No tienes permisos para acceder a esta sección".
- **Token expirado**: Redirect automático a login + toast "Sesión expirada".

### Interacciones
- Login: username + password → submit → si MFA habilitado → input código TOTP → dashboard
- ClaveÚnica: botón que redirige a OIDC → callback → auto-login
- Logout: confirma (opcional) → limpia tokens → redirect login
- MFA enable: escanea QR con app TOTP → ingresa código para verificar → habilitado
- Sidebar: muestra solo módulos según rol del usuario
- Admin usuarios: DataGrid + botones crear/editar/deshabilitar
- Admin roles: tabla de matriz permisos (rol x módulo) con toggles

### Formularios

**Login:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Username | `Input` | ✅ | - |
| Password | `Input (password)` | ✅ | - |

**MFA Verify:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Código TOTP | `Input` | ✅ | 6 dígitos numéricos |

**Crear/Editar Usuario (Admin):**
| Campo | Tipo | Req |
|-------|------|-----|
| Nombre | `Input` | ✅ |
| Email | `Input (email)` | ✅ |
| RUT | `Input` | ✅ |
| Departamento | `Select` | ✅ |
| Rol | `Select` | ✅ |
| Activo | `Toggle` | ❌, default=true |
| MFA requerido | `Toggle` | ❌, default=false |

**Configurar MFA (Perfil):**
| Campo | Tipo | Req |
|-------|------|-----|
| Código verificación | `Input` | ✅: 6 dígitos de la app TOTP |

### Routing
```
/login
/login?mfa=required (step 2 después de credentials válidas)
/logout
/perfil
/perfil/mfa
/admin/usuarios
/admin/usuarios/nuevo
/admin/usuarios/:id
/admin/roles
```

---

## 15. OIRS

### Pantallas
- `/oirs` — Bandeja de reclamos OIRS
- `/oirs/:id` — Detalle de reclamo + seguimiento
- `/oirs/oficina` — Oficina Virtual (bandeja de gestión interna para funcionarios)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `DataGrid` | Organism | Lista de reclamos: código, fecha, solicitante, materia, estado, días restantes |
| `TabPanel` | Organism | Sub-bandejas: Pendientes, En proceso, Respondidos, Cerrados |
| `FilterPanel` | Organism | Filtros por fecha, estado, materia |
| `ActionBar` | Organism | Derivar, Responder, Cerrar |
| `ModalDialog` | Organism | Derivar a departamento, registrar respuesta |
| `Timeline` | Organism | Seguimiento del reclamo |
| `RichTextEditor` | Molecule | Redactar respuesta |
| `Badge` | Atom | Estado, días restantes |
| `AlertToast` | Molecule | Feedback |
| `Pagination` | Molecule | 20 por página |
| `Select` | Atom | Departamento destino |
| `Input` | Atom | Código de seguimiento (búsqueda) |

### Estados visuales
- **Loading**: DataGrid skeleton.
- **Empty**: "No hay reclamos registrados".
- **Error**: Toast "Error al cargar reclamos" + retry.
- **Plazo crítico**: Badge rojo "5 días" cuando quedan ≤5 días hábiles.
- **Plazo vencido**: Badge rojo "Vencido" + tooltip.

### Interacciones
- Click en fila → `/oirs/:id` con detalle + timeline de seguimiento
- Derivar → ModalDialog con Select de departamento + observación
- Responder → ModalDialog con RichTextEditor + botón "Enviar respuesta"
- Cerrar → requiere respuesta registrada primero (bloqueante si no)
- Búsqueda por código de seguimiento (público)
- Notificaciones: al derivar, al responder (simuladas desde frontend, backend envía email/SMS)

### Formularios

**Derivar:**
| Campo | Tipo | Req |
|-------|------|-----|
| Departamento destino | `Select` | ✅ |
| Observación | `Input (textarea)` | ❌ |

**Responder:**
| Campo | Tipo | Req |
|-------|------|-----|
| Respuesta | `RichTextEditor` | ✅ |
| Usar plantilla | `Select` | ❌: dropdown con plantillas predefinidas |

### Routing
```
/oirs
  ?subBandeja=pendientes|proceso|respondidos|cerrados&pagina=1
/oirs/:id
/oirs/oficina
  ?pagina=1&estado=string
```

---

## 16. Portal Ciudadano

### Pantallas
- `/portal` — Home público
- `/portal/tramites` — Consulta de trámites
- `/portal/oirs` — OIRS digital (enviar reclamo)
- `/portal/oirs/:codigo` — Seguimiento de reclamo
- `/portal/verificar` — Verificación QR de documentos
- `/portal/noticias` — Noticias/Avisos
- `/portal/calendario` — Eventos municipales
- `/portal/mapa` — Mapa de servicios municipales
- `/portal/encuestas` — Encuestas ciudadanas
- `/portal/correspondencia` — Enviar email al municipio
- `/portal/facturas` — Ingreso y tracking de facturas proveedor
- `/portal/login` — Login con ClaveÚnica
- `/portal/mis-tramites` — Trámites personalizados (post-login)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `PortalLayout` | Template | Layout público (header simplificado + footer + contenido) |
| `Card` | - | Cards de servicios, noticias, eventos |
| `DataGrid` | Organism | Lista de trámites |
| `SearchBar` | Molecule | Búsqueda por código o RUT |
| `FormField` | Molecule | Campos de formulario OIRS |
| `RichTextEditor` | Molecule | Redactar reclamo/sugerencia |
| `FileUploader` | Molecule | Adjuntar archivos a reclamo |
| `Datepicker` | Atom | Fechas |
| `Select` | Atom | Categoría de reclamo, tipo de trámite |
| `AlertToast` | Molecule | Feedback |
| `Spinner` | Atom | Loading |
| `Badge` | Atom | Estado de trámite |
| `Pagination` | Molecule | 20 por página |
| `Map` (lib externa: Leaflet/Mapbox) | - | Mapa de servicios georreferenciado |
| `QR Scanner` (lib externa) | - | Escáner de código QR |
| `Timeline` | Organism | Seguimiento de reclamo |
| `ModalDialog` | Organism | Confirmaciones |

### Estados visuales
- **Loading**: Spinner + skeleton cards en home.
- **Empty (búsqueda)**: "No se encontraron trámites con ese código/RUT".
- **Error**: Toast "Error al cargar" + retry.
- **QR inválido**: Modal "Documento no válido o código QR incorrecto".
- **Edge cases**: Mapa sin servicios en la zona, calendario sin eventos, noticias sin imagen.

### Interacciones
- Home: grid de cards con acceso a cada módulo
- Búsqueda de trámites: Input + botón Buscar → resultados en DataGrid
- OIRS: formulario multi-paso (tipo → datos → adjuntos → confirmación + código)
- QR: cámara activa para escanear o input manual de código
- Mapa: click en marcador → popup con info del servicio
- Calendario: vista mensual con eventos clickeables → modal detalle
- Encuestas: radio buttons / checkboxes según tipo de pregunta + submit
- Correspondencia: formulario con nombre, email, asunto, mensaje, adjuntos
- Facturas proveedor: Input RUT y folio → seguimiento en timeline
- ClaveÚnica login: botón → redirect OIDC → callback → dashboard personal

### Formularios

**OIRS Digital:**
| Campo | Tipo | Req |
|-------|------|-----|
| Tipo | `Select` | ✅: Reclamo, Sugerencia, Consulta, Solicitud |
| Categoría | `Select` | ✅: según tipo |
| Nombre | `Input` | ✅ |
| Email | `Input (email)` | ✅ |
| Teléfono | `Input` | ❌ |
| Dirección | `Input` | ❌ |
| Materia | `Input` | ✅ |
| Descripción | `RichTextEditor` | ✅ |
| Adjuntos | `FileUploader` | ❌ |

**Correspondencia:**
| Campo | Tipo | Req |
|-------|------|-----|
| Nombre | `Input` | ✅ |
| Email | `Input (email)` | ✅ |
| Asunto | `Input` | ✅ |
| Mensaje | `RichTextEditor` | ✅ |
| Adjuntos | `FileUploader` | ❌ |

**Ingreso Factura Proveedor:**
| Campo | Tipo | Req |
|-------|------|-----|
| RUT Proveedor | `Input` | ✅ |
| Folio Factura | `Input` | ✅ |
| Monto | `Input (number)` | ✅ |
| Archivo XML/PDF | `FileUploader` | ✅ |

### Routing
```
/portal
/portal/tramites?codigo=string&rut=string
/portal/oirs
/portal/oirs/:codigo
/portal/verificar?qr=string
/portal/noticias
/portal/noticias/:id
/portal/calendario
/portal/mapa
/portal/encuestas
/portal/encuestas/:id
/portal/correspondencia
/portal/facturas
/portal/facturas/seguimiento?rut=string&folio=string
/portal/login
/portal/mis-tramites
```

---

## 17. RRHH

### Pantallas
- `/rrhh` — Dashboard RRHH
- `/rrhh/decretos` — Decretos de Personal
- `/rrhh/permisos` — Solicitud y gestión de permisos/vacaciones
- `/rrhh/permisos/nuevo` — Nueva solicitud
- `/rrhh/horas-extras` — Gestión de horas extras
- `/rrhh/horas-extras/nuevo` — Nueva solicitud hora extra
- `/rrhh/licencias` — Licencias de salud
- `/rrhh/licencias/nuevo` — Registrar licencia
- `/rrhh/liquidaciones` — Liquidaciones de sueldo
- `/rrhh/liquidaciones/nuevo` — Carga masiva individual
- `/rrhh/control-horario` — Control horario escritorio
- `/rrhh/marcajes` — Dashboard de marcaje de tiempo (ver también módulo 19)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `TabPanel` | Organism | Navegación entre submódulos RRHH |
| `DataGrid` | Organism | Listas de decretos, permisos, horas extras, licencias, liquidaciones |
| `FilterPanel` | Organism | Filtros por fecha, estado, funcionario |
| `ActionBar` | Organism | Aprobar, Rechazar, Firmar |
| `ModalDialog` | Organism | Detalle, confirmaciones, firma |
| `FormField` | Molecule | Campos de formulario |
| `FileUploader` | Molecule | Carga de documentos (licencias, liquidaciones) |
| `Stepper` | Organism | Flujo de aprobación visual |
| `Timeline` | Organism | Historial de solicitud |
| `Badge` | Atom | Estado |
| `Select` | Atom | Tipo de permiso, funcionario |
| `Datepicker` | Atom | Rango de fechas |
| `Input` | Atom | Horas, montos, folios |
| `Toggle` | Atom | Modalidad compensación/pago |
| `AlertToast` | Molecule | Feedback |
| `Spinner` | Atom | Loading |
| `DrawerPanel` | Organism | Detalle de solicitud |
| `Pagination` | Molecule | 20 por página |

### Estados visuales
- **Loading**: DataGrid skeleton.
- **Empty**: "No hay {solicitudes/decretos/licencias/liquidaciones} registrados".
- **Error**: Toast + retry.
- **Disponibilidad**: Badge verde/amarillo/rojo según días/horas restantes (ej: "10 días disponibles").
- **Edge cases**: Solicitud sin días disponibles (bloquear), liquidaciones sin archivo SMC, licencia sin folio.

### Interacciones
- Click solicitud → DrawerPanel con detalle + acciones según rol
- Aprobar/Rechazar → ModalDialog de confirmación
- Firma individual/masiva → ModalDialog con integración FirmaGob
- Carga masiva liquidaciones → FileUploader que acepta .xlsx/.csv
- Validación mensual horas extras → botón que ejecuta proceso + muestra resultados
- Control horario: botón "Marcar Entrada"/"Marcar Salida" grande + timestamp
- Dashboard RRHH: cards con KPIs (total solicitudes, pendientes, aprobadas hoy)

### Formularios

**Solicitud de Permiso/Vacaciones:**
| Campo | Tipo | Req | Validación |
|-------|------|-----|-----------|
| Tipo | `Select` | ✅ | Vacaciones, Permiso Adm, Matrimonio, etc. |
| Fecha inicio | `Datepicker` | ✅ | >= hoy |
| Fecha término | `Datepicker` | ✅ | >= fecha inicio |
| Días solicitados | `Input (readonly)` | auto | cálculo backend |
| Motivo | `Input (textarea)` | ❌ | |
| Adjuntos | `FileUploader` | ❌ | certificados, etc. |

**Solicitud de Horas Extras:**
| Campo | Tipo | Req |
|-------|------|-----|
| Fecha | `Datepicker` | ✅ |
| Hora inicio | `Timepicker` | ✅ |
| Hora término | `Timepicker` | ✅ |
| Total horas | `Input (readonly)` | auto |
| Modalidad | `Toggle` | ✅: Compensación / Pago |
| Motivo | `Input (textarea)` | ✅ |

**Registrar Licencia de Salud:**
| Campo | Tipo | Req |
|-------|------|-----|
| Funcionario | `Select` | ✅ |
| Fecha inicio | `Datepicker` | ✅ |
| Fecha término | `Datepicker` | ✅ |
| Tipo licencia | `Select` | ✅ |
| Folio/Código | `Input` | ✅ |
| Documento digitalizado | `FileUploader` | ✅: PDF, JPG, PNG |

**Cargar Liquidaciones:**
| Campo | Tipo | Req |
|-------|------|-----|
| Funcionario | `Select` | ✅ (individual) |
| Período (mes/año) | `Select (mes)` + `Input (año)` | ✅ |
| Archivo SMC | `FileUploader` | ❌ (masivo) |
| Archivo PDF | `FileUploader` | ✅ (individual o masivo ZIP) |

**Control Horario (Escritorio):**
| Acción | Componente |
|--------|-----------|
| Marcar Entrada | `Button` grande verde |
| Marcar Salida | `Button` grande rojo |
| Timestamp actual | `Input (readonly)` |
| Historial hoy | Lista de marcaciones del día |

### Routing
```
/rrhh
/rrhh/decretos?pagina=1&estado=string
/rrhh/permisos
/rrhh/permisos/nuevo
/rrhh/permisos/:id
/rrhh/horas-extras
/rrhh/horas-extras/nuevo
/rrhh/horas-extras/:id
/rrhh/licencias
/rrhh/licencias/nuevo
/rrhh/licencias/:id
/rrhh/liquidaciones
/rrhh/liquidaciones/nuevo
/rrhh/liquidaciones/:id
/rrhh/control-horario
/rrhh/marcajes?funcionario=id&fecha=ISO
```

---

## 18. Firma Electrónica

### Pantallas
- Modal/funcionalidad integrada en Detalle de Documento, Despacho y RRHH
- `/firmas/historial` — Historial de todos los intentos de firma
- Modal de firma en el ActionBar cuando aplica

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `ModalDialog` | Organism | Diálogo de firma: seleccionar propósito, confirmar, mostrar estado |
| `SignaturePad` | Molecule | Firma manuscrita (fallback) |
| `Stepper` | Organism | Estados: Pendiente → Enviado → Firmado/Error |
| `DropdownMenu` | Molecule | Propósito de firma (Desatendido, General, Presencial) |
| `Spinner` | Atom | Procesando firma |
| `AlertToast` | Molecule | Feedback de resultado |
| `Timeline` | Organism | Historial de intentos de firma |
| `DataGrid` | Organism | Historial: fecha, documento, firmante, estado, resultado |
| `Badge` | Atom | Estado de firma |
| `FilterPanel` | Organism | Filtros por fecha, estado, firmante |

### Estados visuales
- **Loading**: Spinner en modal + "Enviando a FirmaGob...".
- **Firmado**: Modal se cierra + toast verde "Documento firmado exitosamente".
- **Error**: Toast rojo "Error en firma: {mensaje}" + botón Reintentar (hasta 3 intentos).
- **Timeout**: Toast "La solicitud de firma excedió el tiempo de espera" + botón Reintentar.
- **Fallback manuscrito**: Modal con SignaturePad + instrucciones.
- **Historial vacío**: "No hay firmas registradas".

### Interacciones
- Click "Firmar" en ActionBar → ModalDialog con:
  - Select de Propósito (Desatendido, General, Presencial)
  - Información del documento (nombre, formato)
  - Botón "Iniciar Firma"
- Firma iniciada → Stepper muestra progreso (animación entre estados)
- Firma exitosa → cierre automático del modal + refresh del documento
- Firma fallida → mensaje de error + reintento automático (3 intentos con backoff)
- Firma masiva: Modal con lista de documentos a firmar + progreso por documento
- Historial: DataGrid filtrable + Timeline de intentos por ticket

### Formularios

**Modal de Firma:**
| Campo | Tipo | Req | Notas |
|-------|------|-----|-------|
| Documento | `Input (readonly)` | - | nombre del documento a firmar |
| Propósito | `Select` | ✅ | Desatendido, General, Presencial |
| Firmante | `Input (readonly)` | - | RUN del usuario actual |

### Routing
```
/firmas/historial
  ?fechaDesde=ISO&fechaHasta=ISO&estado=string&firmante=string&pagina=1
```

---

## 19. Marcaje de Tiempo

### Pantallas
- `/marcajes` — Dashboard de marcaje en tiempo real
- `/marcajes/marcar` — Pantalla de marcaje (web)
- `/admin/marcajes` — Administración (consulta global, reportes, exportación)

### Componentes
| Componente | Tipo | Uso |
|-----------|------|-----|
| `DataGrid` | Organism | Lista de marcajes (funcionario, tipo, fecha, hora, método, GPS) |
| `FilterPanel` | Organism | Filtros por fecha, funcionario, tipo, método |
| `ModalDialog` | Organism | Confirmar marcaje, detalle de ubicación GPS |
| `Button` | Atom | Botones grandes: "Marcar Entrada", "Marcar Salida", "Pausa" |
| `Badge` | Atom | Estado (Presente, Ausente, Atraso) |
| `AlertToast` | Molecule | Feedback de marcaje |
| `Spinner` | Atom | Validando GPS |
| `Timeline` | Organism | Marcajes del día (cronológico) |
| `Pagination` | Molecule | 50 por página |
| `Select` | Atom | Funcionario (admin), método |
| `Datepicker` | Atom | Rango de fechas |
| `Toggle` | Atom | Habilitar/deshabilitar marcaje por usuario |

### Estados visuales
- **Loading (dashboard)**: Skeleton con indicadores de asistencias.
- **Loading (marcaje)**: Spinner "Validando ubicación...".
- **Error GPS**: Toast "No se pudo obtener ubicación. Verifique permisos." + opción de marcar sin GPS.
- **Error geocerca**: Toast rojo "Fuera del área permitida para marcaje".
- **Atraso**: Badge rojo "Atraso: XX min".
- **Edge cases**: Múltiples marcajes en el mismo día, intento de marcar fuera de horario laboral.

### Interacciones
- Botón grande "Marcar Entrada" con icono → confirma vía ModalDialog → registra
- Botón "Marcar Salida" → muestra resumen de horas trabajadas antes de confirmar
- Marcaje web: solicita permiso de geolocalización, valida contra geocerca
- Dashboard tiempo real: lista de funcionarios con estado (Presente/Ausente/Atraso), actualiza cada 30s (polling)
- Admin: DataGrid global + filtros + exportar Excel
- Admin: Toggle por usuario para habilitar/deshabilitar control horario
- Cálculo automático de horas: admin ve total horas/minutos por día/semana/mes
- Control horario escritorio: solo disponible desde PC (detectar user agent, bloquear en móvil)

### Formularios
No hay formularios extensos. La acción principal es el marcaje vía botones grandes.

**Admin: Exportar reporte:**
| Campo | Tipo | Req |
|-------|------|-----|
| Fecha desde | `Datepicker` | ✅ |
| Fecha hasta | `Datepicker` | ✅ |
| Funcionario | `Select` | ❌ (todos si vacío) |
| Formato | `Select` | ✅: Excel, PDF |

### Routing
```
/marcajes
/marcajes/marcar
/admin/marcajes
  ?funcionario=id&fechaDesde=ISO&fechaHasta=ISO&tipo=entrada|salida|pausa
  &metodo=presencial|movil|web|qr|escritorio&pagina=1
```

---

## Resumen de Rutas

| Módulo | Ruta principal | Layout |
|--------|---------------|--------|
| Inbox | `/inbox` | AppLayout |
| Registro | `/documentos/nuevo` | AppLayout |
| Consulta | `/documentos` | AppLayout |
| Detalle | `/documentos/:id` | AppLayout |
| Expedientes | `/expedientes` | AppLayout |
| DocOnline | `/documentos/:id?tab=doconline` | AppLayout |
| Despacho | Modal integrado | AppLayout |
| Archivadores | `/archivadores` | AppLayout |
| Reportes | `/reportes` | AppLayout |
| Proveedores | `/proveedores` | AppLayout |
| DocDigital | `/inbox?subBandeja=docdigital` | AppLayout |
| Email | `/email` | AppLayout |
| Facturas | `/facturas` | AppLayout |
| Login | `/login` | AuthLayout |
| Admin | `/admin/*` | AppLayout |
| OIRS | `/oirs` | AppLayout |
| Portal | `/portal/*` | PortalLayout |
| RRHH | `/rrhh/*` | AppLayout |
| Firma | `/firmas/historial` | AppLayout |
| Marcajes | `/marcajes` | AppLayout |
| Admin Marcajes | `/admin/marcajes` | AppLayout |

## Componentes por Tipo (desde ui/AGENTS.md)

### Atoms
Button, Input, Label, Select, Badge, Icon, Spinner, Checkbox, Radio, Toggle, Tooltip, Avatar, Divider, Datepicker

### Molecules
SearchBar, FormField, DataTableCell, Breadcrumb, FileUploader, DropdownMenu, Pagination, BadgeGroup, AlertToast, SignaturePad, RichTextEditor, FilterChip

### Organisms
Header, Sidebar, DataGrid, DocumentCard, InboxPanel, DocumentForm, FilterPanel, ActionBar, TabPanel, ModalDialog, DrawerPanel, Stepper, Timeline, TreeView, ThemeSwitcher

### Templates
AppLayout, AuthLayout, PortalLayout, InboxTemplate, DocDetailTemplate, FormTemplate

---

## 20. Administración del Sistema

### Pantallas
- `/admin/usuarios` — CRUD de usuarios del sistema
- `/admin/roles` — Gestión de roles y permisos RBAC
- `/admin/departamentos` — CRUD de departamentos/organizaciones
- `/admin/configuracion` — Configuración general del sistema
- `/admin/integraciones` — Configuración de APIs externas
- `/admin/auditoria` — Log de accesos y actividad del sistema
- `/admin/respaldos` — Programación y gestión de backups

### Componentes
- **Organisms**: DataGrid, ModalDialog, TabPanel, DrawerPanel, ActionBar, FileUploader
- **Molecules**: SearchBar, FormField, Pagination, AlertToast, Breadcrumb
- **Atoms**: Button, Input, Select, Badge, Spinner, Checkbox, Toggle, Icon

### Estados visuales
- **Loading**: Skeleton en grillas y formularios
- **Empty**: "No hay usuarios registrados", "No hay actividad registrada"
- **Error**: Toast con error + reintentar
- **Edge**: intentar eliminar usuario con documentos activos, desactivar último administrador

### Formularios

**Usuario**
| Campo | Tipo | Requerido | Validación |
|-------|------|-----------|------------|
| Nombre | Input | Sí | Min 3 caracteres |
| RUT | Input | Sí | Formato XX.XXX.XXX-X |
| Email | Input | Sí | Email válido |
| Rol | Select | Sí | Lista de roles del sistema |
| Departamento | Select | No | Lista de departamentos |
| Activo | Toggle | No | Default: true |

**Rol**
| Campo | Tipo | Requerido |
|-------|------|-----------|
| Nombre | Input | Sí |
| Permisos | Checkbox list | Sí (mínimo 1) |

**Configuración General**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| Nombre organismo | Input | Nombre de la institución |
| Logo | FileUpload | Imagen (PNG, SVG, max 2MB) |
| Colores primario/secundario | Input color | Paleta institucional |
| Política contraseñas | FormField group | Largo mínimo, mayúsculas, etc. |
| Intentos máx. bloqueo | Number | Default: 5 |
| MFA obligatorio | Toggle | Default: false |

**Integraciones**
| Campo | Tipo |
|-------|------|
| DocDigital: Endpoint + API Key | Input + Password |
| FirmaGob: Entity + Token + Secret | Input + Password |
| Email: Servidor + Puerto + User + Pass | Input + Number + Input + Password |

### Interacciones
- Click fila usuario → abre modal de edición
- Click en rol → abre panel lateral con lista de permisos (checkboxes)
- Guardar configuración → confirmación + reinicio parcial si aplica
- Exportar auditoría → descarga CSV/Excel
- Backup manual → confirmación + barra de progreso

### Routing
- `/admin/usuarios` — AppLayout
- `/admin/roles` — AppLayout
- `/admin/departamentos` — AppLayout
- `/admin/configuracion` — AppLayout
- `/admin/integraciones` — AppLayout
- `/admin/auditoria` — AppLayout
- `/admin/respaldos` — AppLayout
