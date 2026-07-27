# chileproveedor-integration Specification

## Purpose

External verification of Chilean providers against ChileProveedor API. Auto-completes Razón Social and Giro on match; returns warning on miss or API failure. DI-swappable stub for development.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| CP-01 | ChileProveedor verification | Call external API by RUT at proveedor creation time. On match: auto-fill Razón Social + Giro into proveedor form. On miss: return warning, user completes manually. On API failure: degrade gracefully (stub fallback + warning). MUST NOT block creation. | 1. RUT found → auto-complete Razón Social + Giro 2. RUT not registered → warning "No encontrado en ChileProveedor" 3. API timeout/unreachable → stub returns null, warning "ChileProveedor no disponible" 4. Creation proceeds regardless of verification result |
| CP-02 | IChileProveedorService | Interface at `DocFlow.Domain.Interfaces`: `Task<ChileProveedorResult?> ConsultarPorRutAsync(string rut)`. `ChileProveedorResult` contains RazónSocial, Giro, Dirección. Stub implementation SHALL return null (dev). HTTP implementation calls real API (prod). DI container swaps via config. | 1. Stub returns null → calling code handles gracefully 2. HTTP impl returns populated result on API success 3. HTTP impl returns null on non-200 or timeout |
