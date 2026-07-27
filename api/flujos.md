# Flujos y Máquinas de Estado

---

## Estados de Documento

### Estados Principales

| Estado | Descripción |
|--------|-------------|
| Borrador | Documento en edición, aún no enviado |
| Pendiente | Documento sin recibir por el destinatario |
| Recibido | Documento recibido por el destinatario |
| En Proceso | Documento en tramitación |
| Firmado | Documento con firma electrónica |
| Despachado | Documento enviado al exterior |
| Archivado | Documento archivado (estado final) |
| Cerrado | Documento cerrado (estado final) |
| Anulado | Documento anulado (estado final) |
| Pendiente de Respuesta | Esperando respuesta del destinatario |

### Diagrama de Transiciones

```mermaid
stateDiagram-v2
    [*] --> Borrador
    Borrador --> EnProceso: Enviar
    Borrador --> Anulado
    EnProceso --> Firmado: Firmar
    EnProceso --> Archivado
    EnProceso --> Anulado
    Firmado --> Despachado: Despachar
    Firmado --> Archivado
    Despachado --> Cerrado
    Archivado --> [*]
    Cerrado --> [*]
    Anulado --> [*]

    state Pendiente {
        [*] --> Pendiente
        Pendiente --> Recibido: Recibir
        Pendiente --> Anulado
    }
    state Recibido {
        [*] --> Recibido
        Recibido --> EnProceso: Iniciar trámite
        Recibido --> Archivado
    }
```

---

## Estados por Tipo de Documento

### LLEGAN (Recibidos Externos)

| Formato | Descripción | Estados |
|---------|-------------|---------|
| REC | Recibido | Pendiente → Recibido → En Proceso → Cerrado |
| PAR | Partes | Pendiente → Recibido → En Proceso → Cerrado |

```mermaid
stateDiagram-v2
    [*] --> Pendiente
    Pendiente --> Recibido: Recibir
    Recibido --> EnProceso: Derivar
    EnProceso --> Cerrado: Finalizar
    Pendiente --> Anulado
    Recibido --> Anulado
```

### CIRCULAN (Internos)

| Formato | Descripción | Estados |
|---------|-------------|---------|
| MEM | Memo | Borrador → En Proceso → Firmado → Despachado |
| DES | Despacho | Borrador → En Proceso → Firmado → Despachado |
| CIR | Circular | Borrador → En Proceso → Firmado → Despachado |
| INF | Informe | Borrador → En Proceso → Firmado → Despachado |

```mermaid
stateDiagram-v2
    [*] --> Borrador
    Borrador --> EnProceso: Enviar
    EnProceso --> Firmado: Firmar
    Firmado --> Despachado: Despachar
    Borrador --> Anulado
    EnProceso --> Anulado
    Despachado --> Cerrado
```

### SALEN (Externos)

| Formato | Descripción | Estados |
|---------|-------------|---------|
| OFI | Oficio | Borrador → En Proceso → Firmado → Despachado Exterior |
| RES | Resolución | Borrador → En Proceso → Firmado → Despachado Exterior |
| ORD | Ordinario | Borrador → En Proceso → Firmado → Despachado Exterior |
| CAR | Carta | Borrador → En Proceso → Firmado → Despachado Exterior |

```mermaid
stateDiagram-v2
    [*] --> Borrador
    Borrador --> EnProceso: Enviar
    EnProceso --> Firmado: Firmar
    Firmado --> DespachadoExterior: Despachar
    Borrador --> Anulado
    EnProceso --> Anulado
    DespachadoExterior --> Cerrado
```

---

## Workflow Principal

```
CREAR → DERIVAR → RECIBIR → FIRMAR → OFICINA DE PARTES → DESPACHO
```

| # | Paso | Descripción | Rol Responsable |
|---|------|-------------|-----------------|
| 1 | Crear | Redactar documento en editor online | Remitente (Usuario/Operador) |
| 2 | Derivar | Enviar a trámite interno (revisión/aprobación) | Remitente |
| 3 | Recibir | Aceptar en bandeja del receptor | Receptor |
| 4 | Firmar | Firma electrónica vía FirmaGob → PDF certificado | Firmante / Ministro de Fe |
| 5 | Oficina de Partes | Único punto autorizado para despacho exterior | Operador (Oficina Partes) |
| 6 | Despacho | Envío físico o electrónico al destinatario externo | Operador |

```mermaid
flowchart LR
    A[Crear] --> B[Derivar]
    B --> C[Recibir]
    C --> D[Firmar]
    D --> E[Oficina Partes]
    E --> F[Despachar]
    F --> G[Cerrado]
    D --> H[Archivar]
    C --> I[Anular]
```

---

## Flujos Especializados

| # | Flujo | Pasos | Roles |
|---|-------|-------|-------|
| 1 | Decreto Sección 1 y 2 Pagos | Crear → Revisar → Aprobar → Firmar → OP → Despachar | Revisor → Aprobador → Firmante |
| 2 | Decreto Subsidios | Crear → Revisar → Aprobar → Firmar → OP → Despachar | Revisor → Aprobador → Firmante |
| 3 | Pago Facturas | Solicitar → Validar → Aprobar → Tesorería → Pagar | Solicitante → Aprobador → Tesorería |
| 4 | Decretos Personal | Solicitar RRHH → Revisar → Aprobar Director → Firmar | RRHH → Director → Firmante |
| 5 | Visación Bases Licitación | Preparar → Revisar Comité → Fiscalizar → Firmar | Comité → Fiscal → Firmante |
| 6 | Transparencia Activa | Publicar → Validar → Publicar en Portal | Responsable → Publicador |
| 7 | Transparencia Pasiva / SAI | Recibir → Analizar → Responder → Notificar | Receptor → Analista → Respuesta |
| 8 | Tramitación Libre | Configurable por organización | Configurable |
| 9 | Oficios DocDigital | Recibir DocDigital → Registrar → Derivar Interno | Usuario → OP → Destino |

### 1. Decreto Sección 1 y 2 Pagos

```mermaid
flowchart LR
    A[Crear Decreto] --> B[Revisar]
    B --> C[Aprobar]
    C --> D[Firmar]
    D --> E[OP]
    E --> F[Despachar]
    B --> G[Rechazar]
    C --> G
```

### 2. Decreto Subsidios

```mermaid
flowchart LR
    A[Crear Decreto] --> B[Revisar]
    B --> C[Aprobar]
    C --> D[Firmar]
    D --> E[OP]
    E --> F[Despachar]
    B --> G[Rechazar]
    C --> G
```

### 3. Pago Facturas

```mermaid
flowchart LR
    A[Solicitar Pago] --> B[Validar Factura]
    B --> C[Aprobar]
    C --> D[Tesorería]
    D --> E[Pagar]
    B --> F[Rechazar]
    C --> F
```

### 4. Decretos Personal

```mermaid
flowchart LR
    A[RRHH Solicita] --> B[Revisar]
    B --> C[Aprobar Director]
    C --> D[Firmar]
    D --> E[OP]
    E --> F[Despachar]
    B --> G[Rechazar]
```

### 5. Visación Bases Licitación

```mermaid
flowchart LR
    A[Preparar Bases] --> B[Revisar Comité]
    B --> C[Fiscalizar]
    C --> D[Firmar]
    D --> E[Publicar]
    B --> F[Rechazar]
```

### 6. Transparencia Activa

```mermaid
flowchart LR
    A[Responsable Publica] --> B[Validar]
    B --> C[Publicar en Portal]
    B --> D[Rechazar]
```

### 7. Transparencia Pasiva / SAI

```mermaid
flowchart LR
    A[Recibir Solicitud] --> B[Analizar]
    B --> C[Responder]
    C --> D[Notificar Ciudadano]
    B --> E[Derivar a Depto.]
    E --> B
```

### 8. Tramitación Libre

Workflow configurable por organización. Los pasos y roles se definen en tiempo de configuración.

### 9. Oficios DocDigital

```mermaid
flowchart LR
    subgraph Entrada
        A[Leer Bandeja DocDigital] --> B[Registrar en DocFlow]
        B --> C[Derivar Interno]
    end
    subgraph Salida
        D[Crear Documento] --> E[Firmar]
        E --> F[Enviar a DocDigital]
        F --> G[Distribuir]
    end
```

---

## Flujo OIRS

**Plazo legal:** 20 días hábiles (DECRETO 968)

```mermaid
flowchart LR
    A[Portal Ciudadano] --> B[DocFlow Backend]
    B --> C[OIRS]
    C --> D[Derivar a Depto.]
    D --> E[Analizar]
    E --> F[Responder]
    F --> G[Notificar Ciudadano]
    G --> H[Cerrar]
    E --> I[Solicitar Más Info]
    I --> E
```

**Notificaciones:**
- Recepción: Email al ciudadano con código de seguimiento
- Derivación: Notificación interna al departamento responsable
- Alerta: Cuando plazo restante < 5 días hábiles
- Respuesta: Email/SMS al ciudadano con resolución

---

## Flujo DTE (Facturas SII)

```mermaid
flowchart LR
    A[SII] --> B[Polling Automático]
    B --> C[Validar Timbre]
    C --> D[Registrar en Bandeja]
    D --> E[Revisar]
    E --> F[Aprobar]
    E --> G[Rechazar]
    F --> H[Vincular a Expediente]
    H --> I[Registrar Pago]
    I --> J[Cerrado]
```

**Estados internos DTE:**
```
Recibido → Validado → Pendiente Revisión → Aprobado / Rechazado → Pagado
```

**Validaciones:**
- Integridad del timbre electrónico SII
- RUT proveedor vs ChileProveedor
- Monto vs Orden de Compra (Mercado Público)

---

## Flujo DocDigital

### Entrada

| Paso | Acción | Responsable |
|------|--------|-------------|
| 1 | Polling automático lee bandeja DocDigital | DocDigitalPollingService |
| 2 | Documentos pendientes aparecen en bandeja DocFlow | Sistema |
| 3 | Usuario selecciona documentos a registrar | Usuario |
| 4 | Sistema registra en DocFlow (Formato=REC, Cite=DocDigital:ID) | Sistema |
| 5 | Usuario deriva internamente | Usuario |

### Salida

| Paso | Acción | Responsable |
|------|--------|-------------|
| 1 | Crear documento en DocFlow (Documento Online) | Usuario |
| 2 | Firmar electrónicamente vía FirmaGob | Firmante |
| 3 | Enviar a bandeja DocDigital para distribución | Sistema |
| 4 | Tracking: Pendiente → Entregado → Lectura → Archivado | DocDigital |

```mermaid
flowchart TD
    subgraph Entrada
        A1[Polling DocDigital] --> A2[Bandeja DocFlow]
        A2 --> A3[Seleccionar Documentos]
        A3 --> A4[Registrar en DocFlow]
        A4 --> A5[Derivar Interno]
    end
    subgraph Salida
        B1[Crear Documento Online] --> B2[Firmar FirmaGob]
        B2 --> B3[Enviar a DocDigital]
        B3 --> B4[Distribuir a Organismo]
    end
```

---

## Flujo Email Corporativo

```mermaid
flowchart LR
    A[Servidor Email] --> B[Polling IMAP]
    B --> C[Clasificar por Reglas]
    C --> D[Extraer Adjuntos]
    D --> E[Crear Documento DocFlow]
    E --> F[Notificar Destinatario]
    C --> G[Sin Regla → Bandeja Sin Clasificar]
```

**Reglas de clasificación:**
- Por dominio del remitente (ej: `@sii.cl` → Facturas)
- Por patrón en asunto (ej: "Factura" → DTE)
- Por tipo de adjunto (ej: `.xml` → DTE)

---

## Eventos de Notificación

| # | Evento | Canal | Destinatario |
|---|-------|-------|--------------|
| 1 | Nuevo documento recibido | Email / Sistema | Destinatario |
| 2 | Documento derivado | Email / Sistema | Receptor |
| 3 | Tarea asignada | Email / Sistema | Asignado |
| 4 | Tarea próxima a vencer | Sistema | Asignado |
| 5 | Documento firmado | Email | Remitente |
| 6 | Documento pendiente de recepción | Sistema | Usuario |
| 7 | Factura recibida (DTE) | Sistema | Usuario |
| 8 | Recordatorio respuesta OIRS | Email / SMS | Ciudadano |
| 9 | Cambio de estado | Sistema | Interesados |
| 10 | Nuevo comentario en expediente | Sistema | Participantes |
| 11 | Vencimiento de préstamo archivador | Email | Administrador |
| 12 | Alerta de atraso (marcaje) | Sistema | Usuario + Jefatura |

**Canales disponibles:**
- **Email**: Correo electrónico corporativo (SMTP)
- **Sistema**: Notificación in-app (campanita)
- **SMS**: Mensaje de texto (para OIRS ciudadano)
- **Push**: Notificación push (portal móvil)
