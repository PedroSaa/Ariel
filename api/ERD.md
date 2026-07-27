# Modelo de Datos — DocFlow Infinity

> Entidades, atributos y relaciones del sistema

---

## Diagrama Entidad-Relación

```mermaid
erDiagram
    DOCUMENTO ||--o{ MOVIMIENTO : tiene
    DOCUMENTO ||--o{ ADJUNTO : contiene
    DOCUMENTO ||--o{ OBSERVACION : tiene
    DOCUMENTO ||--o{ REFERENCIA : origen
    DOCUMENTO ||--o{ REFERENCIA : destino
    DOCUMENTO ||--o{ HISTORIAL : registra
    DOCUMENTO ||--o{ TAREA : asigna
    DOCUMENTO ||--o| CONTENIDO : posee
    DOCUMENTO }o--|| USUARIO : creador
    DOCUMENTO }o--|| DEPARTAMENTO : pertenece
    DOCUMENTO }o--|| EXPEDIENTE : agrupa
    DOCUMENTO ||--o{ DOCUMENTO_FACTURA : relacion

    EXPEDIENTE ||--o{ HITO : contiene
    EXPEDIENTE ||--o{ DOCUMENTO : incluye
    EXPEDIENTE ||--o{ TAREA : contiene
    EXPEDIENTE }o--|| USUARIO : creador

    USUARIO ||--o{ TAREA : asignado
    USUARIO ||--o{ MOVIMIENTO : origen
    USUARIO ||--o{ MOVIMIENTO : destino
    USUARIO ||--o{ MARCARJE : registra
    USUARIO ||--o{ PERMISO : solicita
    USUARIO }o--|| DEPARTAMENTO : pertenece

    ARCHIVADOR ||--o{ PRESTAMO_ARCHIVADOR : tiene

    PROVEEDOR ||--o{ FACTURA : emite
    FACTURA ||--o{ DOCUMENTO_FACTURA : vincula

    SOLICITUD_OIRS ||--o{ MOVIMIENTO_OIRS : deriva
    SOLICITUD_OIRS }o--|| USUARIO : creador
```

---

## Entidades

### Documento

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| Correlativo | int | Número correlativo auto-generado |
| TipoFormato | enum(TipoFormato) | REC, PAR, MEM, DES, CIR, INF, OFI, RES, ORD, CAR |
| NumeroDocumento | string | Número identificador externo |
| Estado | enum(EstadoDocumento) | Estado actual del documento |
| FechaDocumento | datetime | Fecha del documento original |
| FechaIngreso | datetime | Fecha de ingreso al sistema |
| FechaRecepcion | datetime? | Fecha de recepción |
| FechaEnvio | datetime? | Fecha de envío |
| FechaVencimiento | datetime? | Fecha de expiración |
| Materia | string | Asunto del documento |
| Remitente | string | Origen del documento |
| Destinatario | string | Destino del documento |
| Prioridad | enum(Prioridad) | Normal, Alta, Urgente |
| Clasificacion | string | Ordinario, Secreto, etc. |
| Categoria | string | Categoría (ej: UASG) |
| SubCategoria | string | Subcategoría (ej: COMPRAS) |
| Cite | string? | Código CITE para trazabilidad |
| FechaCite | datetime? | Fecha de asignación CITE |
| DepartamentoOriginadorId | Guid? | FK → Departamento |
| UsuarioCreadorId | Guid | FK → Usuario |
| ExpedienteId | Guid? | FK → Expediente |
| UsuarioResponsableId | Guid? | FK → Usuario (responsable actual) |
| MedioEnvio | string? | Medio de envío |
| FormaEnvioNombre | string? | Nombre contacto envío |
| FormaEnvioRut | string? | RUT responsable envío |
| IsDeleted | bool | Soft delete |
| CreatedAt | datetime | |
| CreatedBy | Guid | |
| UpdatedAt | datetime? | |
| UpdatedBy | Guid? | |

### Movimiento

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid | FK → Documento |
| TipoMovimiento | enum(TipoMovimiento) | Derivar, Reenviar, Devolver, Recibir, Archivar, Anular |
| UsuarioOrigenId | Guid | FK → Usuario |
| UsuarioDestinoId | Guid? | FK → Usuario |
| DepartamentoOrigenId | Guid? | FK → Departamento |
| DepartamentoDestinoId | Guid? | FK → Departamento |
| Observacion | string? | Nota del movimiento |
| EstadoAnterior | enum(EstadoDocumento) | Estado antes del movimiento |
| EstadoNuevo | enum(EstadoDocumento) | Estado después del movimiento |
| FechaMovimiento | datetime | |
| CreatedAt | datetime | |

### Adjunto

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid | FK → Documento |
| NombreArchivo | string | Nombre original del archivo |
| NombreInterno | string | Nombre en almacenamiento |
| TamanoBytes | long | Tamaño del archivo |
| TipoMime | string | Tipo MIME |
| UsuarioCargaId | Guid | FK → Usuario |
| FechaCarga | datetime | |
| IsDeleted | bool | |

### Contenido

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid | FK → Documento (1:1) |
| PlantillaId | Guid? | FK → Plantilla |
| ContenidoDocx | byte[]? | Contenido del documento online |
| ContenidoHtml | string? | HTML para vista previa |
| Estado | enum(EstadoContenido) | Borrador, Guardado, Firmado |
| Version | int | Número de versión |
| CreatedAt | datetime | |
| UpdatedAt | datetime | |

### Observacion

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid | FK → Documento |
| UsuarioId | Guid | FK → Usuario |
| Contenido | string | Texto de la observación |
| Tipo | enum(TipoObservacion) | Pública, Privada, Interna |
| Fecha | datetime | |
| Editado | bool | |
| FechaEdicion | datetime? | |
| IsDeleted | bool | |

### Referencia

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoOrigenId | Guid | FK → Documento |
| DocumentoDestinoId | Guid | FK → Documento |
| TipoReferencia | enum(TipoReferencia) | Relacionado, DerivaDe, DerivaA |
| Descripcion | string | Descripción de la relación |
| FechaVinculo | datetime | |
| UsuarioId | Guid | FK → Usuario |

### Historial

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid | FK → Documento |
| UsuarioId | Guid | FK → Usuario |
| Accion | string | Tipo de acción |
| Detalle | string | Descripción del cambio |
| Campo | string? | Campo modificado |
| ValorAnterior | string? | Valor anterior |
| ValorNuevo | string? | Valor nuevo |
| EstadoAnterior | enum(EstadoDocumento)? | |
| EstadoNuevo | enum(EstadoDocumento)? | |
| Fecha | datetime | |

### Tarea

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid? | FK → Documento |
| ExpedienteId | Guid? | FK → Expediente |
| Titulo | string | Título de la tarea |
| Descripcion | string? | Descripción detallada |
| UsuarioAsignadoId | Guid | FK → Usuario |
| UsuarioCreadorId | Guid | FK → Usuario |
| Estado | enum(EstadoTarea) | Pendiente, EnProgreso, Completada |
| Prioridad | enum(Prioridad) | |
| FechaLimite | datetime? | |
| NotaCompletacion | string? | Nota al completar |
| DocumentoRespuestaId | Guid? | FK → Documento |
| CreatedAt | datetime | |
| UpdatedAt | datetime | |

### Expediente

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| Nombre | string | Nombre del expediente |
| Descripcion | string? | |
| Estado | enum(EstadoExpediente) | Pendiente, Proceso, Cerrado |
| UsuarioCreadorId | Guid | FK → Usuario |
| FechaCreacion | datetime | |
| UpdatedAt | datetime? | |

### Hito (Carpeta dentro de Expediente)

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| ExpedienteId | Guid | FK → Expediente |
| Nombre | string | Nombre del hito/carpeta |
| Descripcion | string? | |
| Fecha | datetime? | Fecha del hito |
| Estado | bool | Completado? |
| Orden | int | Posición |

### Usuario

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| Rut | string | RUT único |
| Nombre | string | Nombre completo |
| Email | string | |
| PasswordHash | string? | Solo para auth local |
| Rol | enum(RolUsuario) | Administrador, Usuario, Operador, MinistroDeFe, Receptor, Firmante |
| DepartamentoId | Guid? | FK → Departamento |
| ClaveUnicaId | string? | ID de ClaveÚnica |
| MfaEnabled | bool | |
| MfaSecret | string? | |
| IsBlocked | bool | |
| IntentosFallidos | int | |
| UltimoAcceso | datetime? | |
| IsActive | bool | |
| CreatedAt | datetime | |

### Departamento

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| Nombre | string | Nombre del departamento |
| Codigo | string? | Código interno |
| IsActive | bool | |
| CreatedAt | datetime | |

### Proveedor

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Rut | string | PK (RUT sin puntos con guión) |
| Nombre | string | Razón social |
| Giro | string? | Giro comercial |
| Direccion | string? | |
| Telefono | string? | |
| Email | string? | |
| Contacto | string? | Persona de contacto |
| Estado | enum(EstadoProveedor) | Activo, Inactivo |
| CreatedAt | datetime | |
| UpdatedAt | datetime | |

### Archivador

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| Anio | int | Año |
| Mes | int | Mes |
| CajaKardex | int | Número de caja o kardex |
| Descripcion | string? | |
| Estado | enum(EstadoArchivador) | Archivado, Activo, EnPrestamo |
| CreatedAt | datetime | |

### PrestamoArchivador

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| ArchivadorId | Guid | FK → Archivador |
| UsuarioPrestatarioId | Guid | FK → Usuario |
| FechaPrestamo | datetime | |
| FechaDevolucion | datetime? | |
| Estado | string | Activo, Devuelto |

### Factura (DTE)

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| ProveedorRut | string | FK → Proveedor.Rut |
| TipoDTE | enum(TipoDTE) | 33, 34, 56, 61, 52 |
| Folio | int | Número de folio SII |
| Monto | decimal | Monto total |
| FechaEmision | datetime | |
| FechaRecepcion | datetime | |
| RutEmisor | string | RUT del emisor |
| RazonSocialEmisor | string | |
| XmlContent | byte[]? | XML original del DTE |
| TimbreValido | bool? | Resultado validación timbre |
| Estado | enum(EstadoFactura) | Recibida, Validada, PendienteRevision, Aprobada, Rechazada, Pagada |
| ExpedienteId | Guid? | FK → Expediente |
| OrdenCompraId | string? | ID Mercado Público |
| CreatedAt | datetime | |

### DocumentoFactura (vinculación)

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| DocumentoId | Guid | FK → Documento |
| FacturaId | Guid | FK → Factura |
| FechaVinculo | datetime | |

### SolicitudOIRS

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| CodigoSeguimiento | string | Código único para el ciudadano |
| NombreCiudadano | string | |
| EmailCiudadano | string | |
| TelefonoCiudadano | string? | |
| TipoSolicitud | string | Reclamo, Sugerencia, Consulta |
| Descripcion | string | |
| DepartamentoAsignadoId | Guid? | FK → Departamento |
| Estado | enum(EstadoOIRS) | Recibida, EnAnalisis, Derivada, Respondida, Cerrada, Vencida |
| FechaLimite | datetime | Fecha + 20 días hábiles |
| Respuesta | string? | |
| FechaRespuesta | datetime? | |
| CreatedAt | datetime | |

### Permiso (RRHH)

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| UsuarioSolicitanteId | Guid | FK → Usuario |
| TipoPermiso | enum(TipoPermiso) | Vacaciones, Administrativo, Matrimonio, Nacimiento, Defuncion, Sindical, HorasExtras |
| FechaInicio | datetime | |
| FechaTermino | datetime | |
| Motivo | string | |
| Estado | enum(EstadoPermiso) | Pendiente, Aprobado, Rechazado |
| AprobadorId | Guid? | FK → Usuario |
| DocumentoDecretoId | Guid? | FK → Documento (decreto generado) |
| CreatedAt | datetime | |

### Marcaje

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| UsuarioId | Guid | FK → Usuario |
| TipoMarcaje | enum(TipoMarcaje) | Entrada, Salida, Pausa, Ausencia, HoraExtra |
| FechaHora | datetime | |
| Metodo | enum(MetodoMarcaje) | Presencial, Movil, Web, QR, Escritorio |
| Latitud | decimal? | GPS |
| Longitud | decimal? | GPS |
| DentroGeocerca | bool? | |
| FotoReconocimiento | string? | URL de foto (opcional) |
| CreatedAt | datetime | |

### Liquidacion

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | Guid | PK |
| UsuarioId | Guid | FK → Usuario |
| Periodo | string | ej: "2026-05" |
| Monto | decimal | |
| ArchivoPdf | string | URL del PDF |
| Estado | enum(EstadoLiquidacion) | PendienteFirma, Firmada |
| FechaFirma | datetime? | |
| CreatedAt | datetime | |

---

## Enums

### TipoFormato
```csharp
Recibido = 1,    // REC
Partes = 2,      // PAR
Memo = 3,        // MEM
Despacho = 4,    // DES
Circular = 5,    // CIR
Informe = 6,     // INF
Oficio = 7,      // OFI
Resolucion = 8,  // RES
Ordinario = 9,   // ORD
Carta = 10       // CAR
```

### EstadoDocumento
```csharp
Borrador, Pendiente, Recibido, EnProceso, Firmado,
Despachado, Archivado, Cerrado, Anulado, PendienteDeRespuesta
```

### RolUsuario
```csharp
Administrador, Usuario, Operador, MinistroDeFe, Receptor, Firmante
```

### TipoMovimiento
```csharp
Derivar, Reenviar, Devolver, Recibir, Archivar, Anular, Destacar
```

### TipoObservacion
```csharp
Publica, Privada, Interna
```

### TipoReferencia
```csharp
Relacionado, DerivaDe, DerivaA
```

### EstadoTarea
```csharp
Pendiente, EnProgreso, Completada
```

### EstadoExpediente
```csharp
Pendiente, Proceso, Cerrado
```

### EstadoFactura
```csharp
Recibida, Validada, PendienteRevision, Aprobada, Rechazada, Pagada
```

### TipoDTE
```csharp
FacturaElectronica = 33, FacturaExenta = 34,
NotaCredito = 56, NotaDebito = 61, GuiaDespacho = 52
```

### EstadoOIRS
```csharp
Recibida, EnAnalisis, Derivada, Respondida, Cerrada, Vencida
```

### TipoPermiso
```csharp
Vacaciones, Administrativo, Matrimonio, Nacimiento, DefuncionConyuge,
DefuncionHijo, DefuncionPariente, Sindical, HorasExtras
```

### EstadoPermiso
```csharp
Pendiente, Aprobado, Rechazado
```

### TipoMarcaje
```csharp
Entrada, Salida, Pausa, Ausencia, HoraExtra
```

### MetodoMarcaje
```csharp
Presencial, Movil, Web, QR, Escritorio
```

### Prioridad
```csharp
Normal, Alta, Urgente
```

---

## Relaciones Resumidas

| Origen | Cardinalidad | Destino | Descripción |
|--------|-------------|---------|-------------|
| Documento | 1 → N | Movimiento | Movimientos/derivaciones del documento |
| Documento | 1 → N | Adjunto | Archivos adjuntos |
| Documento | 1 → N | Observacion | Notas y observaciones |
| Documento | 1 → N | Referencia | Referencias a otros documentos (origen) |
| Documento | 1 → N | Referencia | Referencias desde otros documentos (destino) |
| Documento | 1 → N | Historial | Auditoría de cambios |
| Documento | 1 → N | Tarea | Tareas asociadas |
| Documento | 1 → 1 | Contenido | Documento online (cuerpo) |
| Documento | N → 1 | Usuario | Creador del documento |
| Documento | N → 1 | Departamento | Departamento al que pertenece |
| Documento | N → 1 | Expediente | Expediente al que está vinculado |
| Expediente | 1 → N | Documento | Documentos del expediente |
| Expediente | 1 → N | Hito | Carpetas/hitos del expediente |
| Expediente | 1 → N | Tarea | Tareas del expediente |
| Expediente | N → 1 | Usuario | Creador del expediente |
| Usuario | 1 → N | Tarea | Tareas asignadas al usuario |
| Usuario | 1 → N | Movimiento | Movimientos originados por el usuario |
| Usuario | 1 → N | Movimiento | Movimientos dirigidos al usuario |
| Usuario | N → 1 | Departamento | Pertenece a un departamento |
| Usuario | 1 → N | Marcaje | Marcajes registrados |
| Usuario | 1 → N | Permiso | Permisos solicitados |
| Archivador | 1 → N | PrestamoArchivador | Préstamos del archivador |
| Proveedor | 1 → N | Factura | Facturas emitidas por el proveedor |
| Factura | 1 → N | DocumentoFactura | Vinculación con documentos |
| Documento | 1 → N | DocumentoFactura | Vinculación con facturas |
| SolicitudOIRS | 1 → N | MovimientoOIRS | Derivaciones de la solicitud |
| SolicitudOIRS | N → 1 | Usuario | Creador de la solicitud |
