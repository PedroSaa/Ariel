# DocFlow Infinity

Sistema de gestión documental municipal con 20 módulos integrados.

**Arquitectura:** Frontend (React 19 SPA) → REST API → Backend (.NET 9) → Base de datos

---

## Módulos

| # | Módulo | Descripción |
|---|--------|-------------|
| 1 | Inbox | Bandeja de entrada con sub-bandejas, filtros y acciones |
| 2 | Registro | Registro de documentos LLEGAN, CIRCULAN, SALEN |
| 3 | Consulta | Búsqueda avanzada con filtros y exportación |
| 4 | Expedientes | Agrupación de documentos por proyecto/hito |
| 5 | Detalle | Vista completa del documento con pestañas |
| 6 | Documento Online | Editor de documentos .docx en navegador |
| 7 | Despacho | Workflow de derivación y despacho |
| 8 | Archivadores | Gestión física de documentos |
| 9 | Reportes | Reportes y estadísticas exportables |
| 10 | Proveedores | Gestión con ChileProveedor y Mercado Público |
| 11 | DocDigital | Integración con plataforma DocDigital del Estado |
| 12 | Email Corporativo | Recepción automática de correos |
| 13 | Facturas DTE | Validación y gestión de DTE del SII |
| 14 | Seguridad | Auth JWT, ClaveÚnica, MFA, RBAC |
| 15 | OIRS | Reclamos ciudadanos con plazo legal |
| 16 | Portal Ciudadano | Portal público SPA con ClaveÚnica |
| 17 | RRHH | Permisos, vacaciones, horas extras, licencias |
| 18 | Firma Electrónica | Integración con FirmaGob |
| 19 | Marcaje de Tiempo | Control de asistencia con geocerca |
| 20 | Administración | Gestión de usuarios, roles, departamentos, configuración del sistema, integraciones, auditoría y respaldos |

---

## Stack

### Frontend
- **React 19** + **Vite** + TypeScript estricto
- **Tailwind CSS** (sin frameworks UI)
- **TanStack Query** (estado servidor)
- **Context + useReducer** (estado global)
- **React Router v7** (SPA con lazy loading)
- **React Hook Form** + **Zod** (formularios)
- **Atomic Design** (atoms / molecules / organisms / templates)

### Backend
- **.NET 9** + **ASP.NET Core**
- **Clean Architecture** (Domain / Application / Infrastructure / Api)
- **CQRS con MediatR**
- **Entity Framework Core 9** (PostgreSQL / SQL Server)
- **JWT Bearer** + refresh tokens con rotación
- **FluentValidation**, **AutoMapper**
- **Serilog**, **Swagger / OpenAPI**
- **xUnit** + **Moq** + **WebApplicationFactory**

### Integraciones Externas
| Servicio | Propósito |
|----------|-----------|
| DocDigital | Comunicaciones oficiales del Estado |
| FirmaGob | Firma electrónica avanzada |
| ClaveÚnica | Autenticación OIDC gobierno de Chile |
| SII DTE | Facturas electrónicas |
| ChileProveedor | Verificación de proveedores |
| Mercado Público | Órdenes de compra |

---

## Getting Started

### Prerrequisitos
- Node.js 22+
- .NET 9 SDK
- PostgreSQL 16+ (desarrollo)
- SQL Server 2022+ (producción)

### Frontend

```bash
cd ui
npm install
npm run dev
```

### Backend

```bash
cd api
dotnet restore
dotnet run --project DocFlow.Api
```

### Base de datos (desarrollo)

```bash
# En api/
dotnet ef database update --project DocFlow.Infrastructure --startup-project DocFlow.Api
```

---

## Estructura del Proyecto

```
├── ui/                          # Frontend React
│   ├── AGENTS.md                # Convenciones del frontend
│   ├── specs.md                 # Especificación frontend (19 módulos)
│   └── src/
│       ├── components/          # Atomic Design
│       │   ├── atoms/
│       │   ├── molecules/
│       │   ├── organisms/
│       │   └── templates/
│       ├── pages/
│       ├── hooks/
│       ├── contexts/
│       ├── lib/
│       ├── routes/
│       └── types/
│
├── api/                         # Backend .NET
│   ├── AGENTS.md                # Convenciones del backend
│   ├── specs.md                 # Especificación backend (19 módulos)
│   ├── ERD.md                   # Modelo de datos
│   ├── flujos.md                # Máquinas de estado y workflows
│   ├── DocFlow.Domain/
│   ├── DocFlow.Application/
│   ├── DocFlow.Infrastructure/
│   └── DocFlow.Api/
│
├── specs.md                     # Especificación global
└── README.md
```

---

## Licencia

Privada.
