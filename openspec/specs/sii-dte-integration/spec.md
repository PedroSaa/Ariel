# sii-dte-integration Specification

## Purpose

Receipt and processing of Chilean electronic invoices (DTE) via SII — pull DTE XML from SII, parse into Factura entities, match against Mercado Público purchase orders. MVP is stub-only for all external integrations.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| SI-01 | Factura entity | Full invoice entity: Id, ProveedorId, ProveedorNombre, ProveedorRut (owned Rut VO), Folio, TipoDte (enum 33/34/35/40/56/59), MontoTotal, FechaEmision, FechaRecepcion, Estado lifecycle (Recibido→Pendiente→Validada→Aprobada/Rechazada→Pagada), audit fields (ValidadoPor, AprobadoPor, etc.), Historial owned collection. | 1. DTE received → Factura created in Recibido state 2. DTE goes through validation → approval → payment 3. History tracked for every state change |
| SI-02 | ISiiDteInboxService | Contract for pulling DTE envelopes from SII. Returns IReadOnlyList<SiiDteEnvelope> with XmlContent + ReceivedAt. Stub implementation returns empty list. | 1. Pull → envelope list (stub: empty) |
| SI-03 | IDteXmlParser | Contract for parsing DTE XML into ParsedFacturaDraft (ProveedorId, Folio, TipoDte, MontoTotal, FechaEmision). Stub returns null. | 1. Parse valid XML → ParsedFacturaDraft 2. Parse invalid XML → null (stub: null) |
| SI-04 | IMercadoPublicoMatcher | Contract for matching Factura against Mercado Público OC. Returns MercadoPublicoMatchResult (OcNumber, IsMatch). Stub returns null. | 1. Match → match result (stub: null) |
| SI-05 | FacturaRepository | Full EF Core repository: CRUD, GetByClaveDteAsync (proveedorId + tipoDte + folio), GetListAsync with filters (SubBandeja, Formato, Proveedor, ProveedorId, FechaDesde, FechaHasta, Estado). SubBandeja maps to Estado values for UI filtering. | 1. Create factura 2. Query by composite key (unique constraint) 3. List with multiple filters |
| SI-06 | Frontend FacturasPage | UI at /facturas: DataGrid with filters (proveedor, estado, fecha, tipo DTE), sub-bandeja tabs, detail view. | 1. List with filters 2. Sub-bandeja filtering 3. Detail view |

## Entities
Factura, FacturaHistorialEntry (owned)

## Enums
EstadoFactura (Recibido/Pendiente/Revision/Validada/Aprobada/Rechazada/Pagada), TipoDTE (33-59)

## Status
⚠️ Partial — Entity, Repository, Frontend complete. All external integrations are stubs. No SII inbox polling service. No controller may exist.
