# Delta for document-registration

## ADDED Requirements

### REQ-11: Post-Registration DocumentoOnline Creation

After a `Documento` is created via `POST /api/documentos`, the system SHALL check whether the document's `Formato` has a configured template. If a template exists, the system MUST create a `DocumentoOnline` record (linked 1:1 to the new `Documento`) with `contenidoEstado=Borrador` and `plantillaRuta` resolved via `IPlantillaResolver`. The POST response and behavior SHALL remain unchanged (201 + Location header) — this creation is a synchronous side effect.

#### Scenario: DocumentoOnline created for RESUMIBLE format

- GIVEN a valid CreateDocumentCommand with `Formato=RES` (which has a configured template)
- WHEN `POST /api/documentos` creates the Documento
- THEN a `DocumentoOnline` record is created with `contenidoEstado=Borrador`
- AND `plantillaRuta` points to the RES template on the filesystem
- AND the response remains `201 Created` with the Location header unchanged

#### Scenario: No DocumentoOnline for non-template format

- GIVEN a valid CreateDocumentCommand with `Formato=CAR` (no configured template)
- WHEN `POST /api/documentos` creates the Documento
- THEN no `DocumentoOnline` record is created
- AND the response remains `201 Created` normally

#### Scenario: Template resolution failure

- GIVEN a Documento is created with a format that claims to have a template
- WHEN `IPlantillaResolver` cannot find the template file on disk
- THEN the Documento is still created successfully (201)
- AND `DocumentoOnline` is NOT created
- AND a warning is logged
