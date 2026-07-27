# portal-ciudadano Specification

## Purpose

Citizen-facing web portal — public access to municipal services: track procedures, submit OIRS requests, view notices and calendar. No authentication required for most features; OIRS submission requires minimal personal data.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| PC-01 | Portal layout | Public layout with header, navigation, and content area. Route prefix: /portal/. No sidebar or auth guard. | 1. Public user accesses /portal → PortalLayout renders |
| PC-02 | Portal home page | GET /portal — landing page with welcome message, quick links to trámites, OIRS, noticias, calendario. | 1. Load → welcome + links |
| PC-03 | Portal trámites | GET /portal/tramites — list of municipal procedures with search and category filter. Each trámite shows name, description, requirements, estimated time. | 1. List procedures 2. Search/filter 3. View procedure detail |
| PC-04 | Portal OIRS | GET /portal/oirs — citizen-facing OIRS submission form (name, email, phone, matter, description). Submit creates SolicitudOirs via IPortalCiudadanoOirsGateway. Tracking code displayed after submission. | 1. Submit → SolicitudOirs created with codigo_seguimiento 2. Tracking code generated 3. Form validation |
| PC-05 | Portal acceso | GET /portal/acceso — authenticated-area access page. Links to ClaveÚnica login and local login. Post-login redirects to internal /inbox. | 1. Access page with login options 2. Redirect after login |
| PC-06 | IPortalCiudadanoOirsGateway | Gateway for portal-created OIRS requests: RegistrarSolicitudAsync (create + save), ActualizarEstadoAsync, ObtenerPorCodigoSeguimientoAsync (lookup by tracking code). Implementation delegates to IOirsRepository. | 1. Create solicitud → persisted + tracked 2. Lookup by code → solicitud detail |

## Entities
SolicitudOirs (shared with OIRS module)

## Enums
EstadoOIRS (shared)

## Status
✅ Frontend Complete — 4 portal pages with PortalLayout. Backend minimal — IPortalCiudadanoOirsGateway implemented. Full Portal controller (tramites, noticias, calendario endpoints) may be missing.
