# facturas-dte-frontend Specification

## Purpose

Frontend for DTE invoice management — list, filter, view, and take actions on electronic invoices (Facturas). Consumes Factura API endpoints and provides sub-bandeja organization for workflow states.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| FA-01 | FacturasPage | UI at /facturas: DataGrid with columns (folio, proveedor, monto, estado, fecha emisión, fecha recepción). Sub-bandeja quick filters: Recibidas, Pendientes, En Revisión, Aprobadas, Rechazadas, Pagadas. Row click navigates to detail. | 1. Load → DataGrid with all facturas 2. Sub-bandeja filter → filtered by estado 3. Row click → detail page |
| FA-02 | Factura detail | Detail view with full invoice info, state history timeline, and action buttons (Validar, Aprobar, Rechazar, Pagar) based on current estado. | 1. Load detail → invoice data + history 2. Action button enabled based on state |
| FA-03 | Factura API client | lib/api/facturas.ts with typed functions: listFacturas(filters), getFactura(id), validarFactura(id), aprobarFactura(id), rechazarFactura(id, motivo), pagarFactura(id). | 1. List with filters 2. CRUD actions |
| FA-04 | useFacturas hook | Custom hook with TanStack Query: useFacturaList(filters), useFactura(id), useValidarMutation, useAprobarMutation, useRechazarMutation, usePagarMutation. Cache invalidation on mutation success. | 1. Optimistic updates 2. Cache invalidation |
| FA-05 | Types | TypeScript types matching Factura entity: Factura (id, proveedorId, proveedorNombre, folio, tipoDte, montoTotal, fechaEmision, fechaRecepcion, estado, historial), FacturaFilters, FacturaHistorialEntry. | 1. Type safety for API responses |

## Entities (backend)
Factura, FacturaHistorialEntry (owned)

## Enums (backend)
EstadoFactura, TipoDTE

## Status
⚠️ Partial — Frontend (Page, Hook, API client, Types) complete. Backend Factura API controller is undeveloped. The FacturaRepository exists but needs controller endpoints to expose.
