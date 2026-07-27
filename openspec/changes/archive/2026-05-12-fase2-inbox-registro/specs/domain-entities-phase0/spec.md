# Delta for Domain Entities Phase 0

## ADDED Requirements

### Requirement: Documento Entity Flow-Type Fields (REQ-XX)

Documento entity SHALL be expanded with 10+ nullable flow-specific fields. All new fields MUST be backward-compatible (nullable) and MUST NOT break existing Bandeja queries. The existing `Crear()` factory SHALL remain unmodified.

**LLEGAN fields:** `CargoRemitente` (string?), `InstitucionOrigen` (string?), `NroDocumentoOrigen` (string?), `CheckDigit` (string?)
**CIRCULAN fields:** `ParaDestinatarios` (string? — JSON array of Guids), `DeArea` (string?)
**SALEN fields:** `DestinatarioExterno` (string?), `CargoDestinatario` (string?), `InstitucionDestino` (string?), `ViaEnvio` (string?)
**Global:** `Folios` (int?), `TipoDocumentoEnum` (TipoDocumento?), `Urgente` (bool?), `Reservado` (bool?)

#### Scenario: LLEGAN fields persisted with others null

- GIVEN a Documento created with flow=LLEGAN
- WHEN the entity is persisted
- THEN CargoRemitente, InstitucionOrigen, NroDocumentoOrigen, CheckDigit are stored with their values
- AND ParaDestinatarios, DeArea, DestinatarioExterno, CargoDestinatario, InstitucionDestino, ViaEnvio remain null

#### Scenario: CIRCULAN Para stored as JSON array

- GIVEN a Documento created with flow=CIRCULAN and 3 ParaDestinatarios
- WHEN the entity is persisted
- THEN the ParaDestinatarios column contains a JSON string like `["guid1","guid2","guid3"]`
- AND DeArea stores the originating area name

#### Scenario: SALEN fields stored correctly

- GIVEN a Documento created with flow=SALEN
- WHEN the entity is persisted
- THEN DestinatarioExterno, CargoDestinatario, InstitucionDestino, ViaEnvio are stored
- AND LLEGAN/CIRCULAN fields remain null

#### Scenario: Existing Bandeja queries unaffected

- GIVEN existing BandejaRepository queries
- WHEN BandejaController endpoints are called after migration
- THEN all existing inbox endpoints return documents with the same schema as before
- AND the expanded Documento fields do not cause SELECT or JOIN failures
