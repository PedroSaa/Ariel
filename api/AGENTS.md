### Stack Backend

**Stack confirmado:**
- .NET 9 + ASP.NET Core + C# 13
- Clean Architecture: Domain / Application / Infrastructure / Api
- EF Core 9 (ORM), PostgreSQL (desarrollo) / SQL Server (producción)
- MediatR (CQRS), FluentValidation, AutoMapper
- JWT Bearer + refresh tokens con rotación
- Serilog, Swagger / OpenAPI, xUnit + Moq + WebApplicationFactory

**Arquitectura split:**
- Frontend → REST API → Backend (.NET 9) → Base de datos
- Toda la lógica de negocio, persistencia e integraciones en backend

---

### Clean Architecture Structure

```
api/
├── DocFlow.sln
│
├── DocFlow.Domain/                       # Sin dependencias externas
│   ├── Entities/                         # Documento, Expediente, Usuario, Movimiento, etc.
│   │   ├── Documento.cs
│   │   ├── Expediente.cs
│   │   ├── Usuario.cs
│   │   ├── Movimiento.cs
│   │   ├── Adjunto.cs
│   │   ├── Observacion.cs
│   │   ├── Referencia.cs
│   │   ├── Historial.cs
│   │   ├── Tarea.cs
│   │   ├── Proveedor.cs
│   │   ├── Archivador.cs
│   │   └── Factura.cs
│   ├── ValueObjects/                     # RUT, Cite, Prioridad, Email
│   ├── Enums/                            # EstadoDocumento, TipoFormato, RolUsuario
│   ├── DomainEvents/                     # DocumentoCreadoEvent, DocumentoFirmadoEvent
│   └── Interfaces/                       # IDocumentoRepository, IExpedienteRepository, etc.
│
├── DocFlow.Application/                  # Depende solo de Domain
│   ├── Common/
│   │   ├── Behaviors/                    # ValidationBehavior, LoggingBehavior
│   │   ├── Exceptions/                   # NotFoundException, ValidationException
│   │   └── Mappings/                     # MappingProfile (AutoMapper)
│   ├── Documentos/
│   │   ├── Commands/
│   │   │   ├── CrearDocumento/
│   │   │   ├── ActualizarDocumento/
│   │   │   ├── EliminarDocumento/
│   │   │   ├── DerivarDocumento/
│   │   │   ├── RecibirDocumento/
│   │   │   ├── FirmarDocumento/
│   │   │   └── ArchivarDocumento/
│   │   ├── Queries/
│   │   │   ├── GetDocumento/
│   │   │   ├── ListDocumentos/
│   │   │   └── SearchDocumentos/
│   │   ├── DTOs/
│   │   └── Validators/
│   ├── Bandeja/
│   ├── Expedientes/
│   ├── Auth/
│   ├── Facturas/
│   ├── Oirs/
│   ├── RRHH/
│   ├── Proveedores/
│   ├── Archivadores/
│   ├── Reportes/
│   └── Integraciones/                    # Interfaces de servicios externos
│       ├── IDocDigitalService.cs
│       ├── IFirmaGobService.cs
│       ├── IClaveUnicaService.cs
│       └── ISIIService.cs
│
├── DocFlow.Infrastructure/               # Depende de Application
│   ├── Data/
│   │   ├── DocFlowDbContext.cs
│   │   ├── Configurations/               # Fluent API EntityTypeConfigurations
│   │   │   ├── DocumentoConfiguration.cs
│   │   │   ├── ExpedienteConfiguration.cs
│   │   │   └── ...
│   │   └── Migrations/
│   ├── Repositories/                     # Implementaciones concretas
│   ├── Auth/
│   │   ├── JwtProvider.cs
│   │   └── ClaveUnicaService.cs
│   ├── Services/                         # Implementaciones de servicios externos
│   │   ├── DocDigitalService.cs
│   │   ├── FirmaGobService.cs
│   │   ├── EmailService.cs
│   │   └── SIIPollingService.cs
│   ├── FileStorage/
│   │   └── LocalFileStorageService.cs
│   ├── BackgroundJobs/                   # Hosted Services (polling)
│   │   ├── DocDigitalPollingService.cs
│   │   ├── EmailPollingService.cs
│   │   └── SIIPollingService.cs
│   └── DependencyInjection.cs
│
└── DocFlow.Api/                          # Depende de Infrastructure + Application
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── DocumentosController.cs
    │   ├── BandejaController.cs
    │   ├── ExpedientesController.cs
    │   ├── ArchivadoresController.cs
    │   ├── ProveedoresController.cs
    │   ├── FacturasController.cs
    │   ├── ReportesController.cs
    │   ├── FirmasController.cs
    │   ├── DocDigitalController.cs
    │   ├── OirsController.cs
    │   ├── RRHHController.cs
    │   └── MarcajesController.cs
    ├── Middleware/
    │   ├── ExceptionHandlerMiddleware.cs
    │   └── RequestLoggingMiddleware.cs
    ├── Filters/
    │   └── RoleAuthorizationFilter.cs
    └── Program.cs
```

---

### Convenciones

**CQRS con MediatR:**
- Cada operación es un Command (escritura) o Query (lectura)
- Handlers en la misma carpeta que Command/Query
- Pipeline behaviors: `ValidationBehavior` → `LoggingBehavior`
- Commands retornan `Result<T>` (OneOf / FluentResults)

**Validación:**
- FluentValidation en cada Command/Query
- `ValidationBehavior` pipeline registra errores automáticamente
- Validación de negocio en Application, validación de datos en FluentValidation

**Mapping:**
- AutoMapper profiles por feature en `Application/Common/Mappings/`
- DTOs planos, sin lógica

**EF Core:**
- Configuración Fluent API en `Infrastructure/Data/Configurations/`
- Naming: snake_case en BD para compatibilidad PostgreSQL
- Soft delete (`IsDeleted` flag) en entidades principales
- Auditable entities: `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`

**Controllers:**
- Delgados: reciben request → delegan a MediatR → retornan response
- Atributo `[Authorize(Roles = "...")]` para RBAC
- Error handling global via `ExceptionHandlerMiddleware`

**Autenticación:**
- JWT con access + refresh token
- Refresh token con rotación (nuevo token invalida anterior)
- ClaveÚnica OIDC como login externo
- MFA (TOTP) como segundo factor opcional

**Integraciones Externas:**
- Resiliencia con Polly (retry + circuit breaker)
- Timeout configurable por servicio
- Logging detallado de requests/responses externos
- Cache de respuestas cuando aplica

**Background Jobs:**
- Hosted Services para polling (DocDigital, Email, SII)
- Intervalo configurable por servicio
- Estado de última ejecución en BD para tracking

**Tests:**
- xUnit + Moq para unit tests (Application layer)
- WebApplicationFactory para integration tests (Api layer)
- InMemoryProvider / Testcontainers para tests de Infrastructure
- Naming: `{Feature}Tests.{Scenario}`

**Logging:**
- Serilog con sinks: Console, File, Seq (opcional)
- Structured logging con context tags
- Correlation ID por request

---

### Módulos API

| Módulo | Endpoints | Feature Flags |
|--------|-----------|---------------|
| Auth | `POST /api/auth/login`, `/logout`, `/refresh`, `GET /me` | auth |
| Auth ClaveÚnica | `GET /api/auth/claveunica`, `/claveunica/callback` | auth.claveunica |
| Auth MFA | `POST /api/auth/mfa/enable`, `/verify`, `/disable` | auth.mfa |
| Documentos | `GET\|POST\|PUT\|DELETE /api/documentos`, `GET /{id}` | documentos |
| Documentos Adjuntos | `GET\|POST /api/documentos/{id}/adjuntos`, `DELETE /{adjuntoId}` | documentos.adjuntos |
| Documentos Tareas | `GET\|POST /api/documentos/{id}/tareas`, `PUT /{tareaId}` | documentos.tareas |
| Documentos Observaciones | `GET\|POST /api/documentos/{id}/observaciones` | documentos.observaciones |
| Documentos Referencias | `GET\|POST /api/documentos/{id}/referencias` | documentos.referencias |
| Documentos Historial | `GET /api/documentos/{id}/historial` | documentos.historial |
| Bandeja | `GET /api/bandeja`, `POST /{id}/recibir`, `/derivar`, `/reenviar`, `/devolver`, `/archivar`, `/anular`, `/destacar` | bandeja |
| Bandeja DocDigital | `GET /api/docdigital/bandeja`, `POST /registrar`, `POST /enviar` | docdigital |
| Expedientes | `GET\|POST /api/expedientes`, `GET\|PUT /{id}`, `GET\|POST /{id}/documentos`, `GET /{id}/bitacora`, `GET /{id}/historial` | expedientes |
| Archivadores | `GET\|POST /api/archivadores`, `GET\|PUT /{id}`, `POST /{id}/prestamo`, `/devolucion` | archivadores |
| Proveedores | `GET\|POST /api/proveedores`, `GET\|PUT /{id}`, `PUT /{id}/activar`, `/desactivar` | proveedores |
| Facturas DTE | `GET\|POST /api/facturas`, `GET /{id}`, `POST /{id}/validar`, `/aprobar`, `/rechazar`, `/pagar` | facturas |
| Firma Electrónica | `POST /api/firmas/tickets`, `GET /{id}`, `POST /{id}/validate`, `GET /historial` | firmas |
| OIRS | `GET\|POST /api/oirs`, `GET\|PUT /{id}`, `POST /{id}/derivar` | oirs |
| OIRS Oficina Virtual | `GET /api/oirs/oficina/bandeja`, `POST /{id}/derivar-interno`, `/responder`, `GET /{id}/trazabilidad` | oirs.oficina |
| Portal Ciudadano | `GET /api/portal/tramites`, `POST /portal/oirs`, `GET /portal/noticias`, `/calendario`, `/mapa`, `/encuestas`, `/correspondencia`, `/facturas` | portal |
| Admin Portal | `GET\|PUT /api/admin/portal/contenido` | portal.admin |
| RRHH Permisos | `POST /api/rrhh/permisos`, `GET /historial`, `GET /disponibilidad` | rrhh |
| RRHH Horas Extras | `POST /api/rrhh/horas-extras`, `POST /validar-mensual`, `GET /memo-mensual` | rrhh.horas-extras |
| RRHH Licencias | `POST /api/rrhh/licencias`, `GET /historial` | rrhh.licencias |
| RRHH Liquidaciones | `POST /api/rrhh/liquidaciones`, `GET /historial`, `POST /firmar-masivo` | rrhh.liquidaciones |
| Marcaje Tiempo | `POST /api/marcajes`, `GET /historial`, `GET /hoy`, `GET /funcionario/{id}` | marcajes |
| Control Horario | `POST /api/control-horario/marcar`, `GET /historial`, `GET /exportar` | control-horario |
| Reportes | `POST /api/reportes`, `GET /{id}/descargar` | reportes |
| Catálogos | `GET /api/usuarios`, `/departamentos`, `/formatos-documento`, `/estados`, `/categorias` | catalogos |
| Administración | `GET\|POST\|PUT /api/admin/usuarios`, `PUT /{id}/activar\|desactivar`, `POST /reset-password` | admin |
| Admin Roles | `GET\|POST\|PUT /api/admin/roles` | admin.roles |
| Admin Departamentos | `GET\|POST\|PUT /api/admin/departamentos` | admin.departamentos |
| Admin Configuración | `GET\|PUT /api/admin/configuracion` | admin.config |
| Admin Integraciones | `GET\|PUT /api/admin/integraciones` | admin.integraciones |
| Admin Auditoría | `GET /api/admin/auditoria` | admin.auditoria |
| Admin Respaldos | `GET\|POST /api/admin/respaldos` | admin.respaldos |

---

### Integraciones Externas

| Servicio | Autenticación | Endpoint | Propósito |
|----------|--------------|----------|-----------|
| DocDigital | OAuth2 Client Credentials | `https://api.doc.digital.gob.cl` | Comunicaciones oficiales Estado |
| FirmaGob | JWT (ENTITY + API_TOKEN + RUN + SECRET) | `https://api.firma.digital.gob.cl` | Firma electrónica avanzada |
| ClaveÚnica | OIDC Authorization Code | `https://accounts.claveunica.gob.cl` | Autenticación gobierno |
| SII DTE | - | `https://www.sii.cl` | Recepción facturas electrónicas |
| ChileProveedor | - | `https://www.chileproveedor.cl` | Verificación de proveedores |
| Mercado Público | - | `https://www.mercadopublico.cl` | Órdenes de compra |

---

### Roles y Permisos

| Rol | Bandeja | Crear Doc | Derivar | Firmar | Admin | Reportes |
|-----|---------|-----------|---------|--------|-------|----------|
| Administrador | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Usuario | ✅ | ✅ | ✅ | ❌ | ❌ | Ver |
| Operador | ✅ | ✅ | ✅ | ❌ | ❌ | Ver |
| Ministro de Fe | ✅ | ❌ | ❌ | ✅ | ❌ | ❌ |
| Receptor | ✅ (recibir) | ❌ | ✅ | ❌ | ❌ | ❌ |
| Firmante | ✅ | ❌ | ❌ | ✅ | ❌ | ❌ |

---

### OpenCode Skill Integration

**Intent → Skill Mapping (Backend-specific):**
- Feature / new functionality → `spec-driven-development`, then `incremental-implementation`
- API design → `api-and-interface-design`
- Bug / failure → `debugging-and-error-recovery`
- Refactoring → `code-simplification`
- Code review → `code-review-and-quality`

**Core Rules (same as root AGENTS.md):**
- If a task matches a skill, invoke it via `skill` tool
- Never implement directly if a skill applies
- Always follow the skill instructions exactly
