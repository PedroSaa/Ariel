# documento-online Specification

## Purpose

WYSIWYG online .docx editing embedded in the document detail page. Uses OnlyOffice Document Server for native-format editing with template loading by `Documento.Formato`, versioned saves, PDF export, dynamic Mail Merge fields, and role-based permissions.

## Requirements

### REQ-ONL-01: DocumentoOnline Entity

The system MUST maintain a `DocumentoOnline` entity linked 1:1 to `Documento`. It SHALL store `plantillaRuta` (resolved template path), `contenidoEstado` (Borrador|Guardado|Firmado), `versionActual`, `editadoPor`, and `fechaEdicion`. The entity is created automatically when a `Documento` with a template-mapped `Formato` is registered.

#### Scenario: Entity created on document registration

- GIVEN a Documento is registered with Formato=RES and a RES template is configured
- WHEN the document is persisted
- THEN a DocumentoOnline record is created with `contenidoEstado=Borrador` and `plantillaRuta` pointing to the RES template

#### Scenario: No entity for formats without templates

- GIVEN a Documento is registered with Formato=CAR and no CAR template is configured
- WHEN the document is persisted
- THEN no DocumentoOnline record is created

### REQ-ONL-02: Template Loading and OnlyOffice Config

`GET /api/documentos/{id}/online/config` MUST return OnlyOffice configuration JSON: `document.url` (template .docx download URL), `editorConfig.user.id`/`.name`, `editorConfig.callbackUrl`, `editorConfig.mode` (edit|view), and `permissions` object. `IPlantillaResolver` SHALL map `Documento.Formato` → filesystem template path. Templates SHALL be `.docx` files stored under a configured `Plantillas/` directory.

#### Scenario: Config for editable document

- GIVEN user with role Administrador opens a document with a configured template
- WHEN `GET /api/documentos/{id}/online/config` is called
- THEN `permissions.edit=true`, `editorConfig.mode=edit`, and `document.url` returns the resolved .docx template

#### Scenario: Config for read-only user

- GIVEN an authenticated user with no edit role opens the document
- WHEN `GET /api/documentos/{id}/online/config` is called
- THEN `permissions.edit=false` and `editorConfig.mode=view`

#### Scenario: Template not found

- GIVEN no template exists for the document's Formato
- WHEN `GET /api/documentos/{id}/online/config` is called
- THEN the endpoint returns 404 with message "No hay plantilla configurada para este formato"

### REQ-ONL-03: OnlyOffice Editor Embed

The `<DocumentEditor>` React component from `@onlyoffice/document-editor-react` MUST render an embedded OnlyOffice editor configured via the `/online/config` endpoint. In `DocDetailPage`, it SHALL appear as a 7th tab labeled "Documento Online" (`?tab=doconline`). The tab SHALL be visible only when `documento.formato` has a configured template and the user has view permission. The editor SHALL lazy-load the React component only when the tab becomes active.

#### Scenario: Editor loads on tab activation

- GIVEN a document with Formato=RES has a configured template
- WHEN the user clicks the "Documento Online" tab
- THEN the `<DocumentEditor>` component mounts and renders the OnlyOffice editor with the template

#### Scenario: Tab hidden when no template

- GIVEN a document with Formato=CAR has no configured template
- WHEN `DocDetailPage` renders
- THEN only 6 tabs are shown; the "Documento Online" tab is absent

### REQ-ONL-04: Save via OnlyOffice Callback

`POST /api/documentos/{id}/online/callback` MUST receive the edited .docx from OnlyOffice Document Server. The backend SHALL validate the JWT token in the callback payload, create a new `VersionDocumentoOnline` record (full .docx copy), update `DocumentoOnline.contenidoEstado` to `Guardado`, increment `versionActual`, store the .docx as an `Adjunto` on the parent `Documento` with `tipoAdjunto=DocumentoOnline`, and return status `{"error":0}` per OnlyOffice callback contract.

#### Scenario: Successful save creates version

- GIVEN user edits the document in OnlyOffice and triggers save
- WHEN OnlyOffice POSTs the callback with valid JWT and .docx bytes
- THEN a new `VersionDocumentoOnline` is created with version number = `versionActual + 1`
- AND `contenidoEstado` is set to `Guardado`
- AND an `Adjunto` record is created on the parent `Documento`

#### Scenario: Callback with invalid JWT

- GIVEN OnlyOffice POSTs the callback with an invalid or expired JWT
- WHEN the backend processes the request
- THEN it returns `{"error":1}` per OnlyOffice spec and does NOT persist changes

### REQ-ONL-05: PDF Export

`POST /api/documentos/{id}/online/export` MUST invoke the OnlyOffice Conversion API to convert the current document version to PDF. The endpoint SHALL return the PDF file as `application/pdf` with `Content-Disposition: attachment`. If conversion fails, SHALL return 502 with error details.

#### Scenario: Export current version to PDF

- GIVEN a document has at least one saved version (content not Borrador)
- WHEN `POST /api/documentos/{id}/online/export` is called
- THEN OnlyOffice Conversion API is invoked and a PDF is returned

#### Scenario: Export when no saved version exists

- GIVEN the document's `contenidoEstado` is `Borrador` (never saved)
- WHEN `POST /api/documentos/{id}/online/export` is called
- THEN the endpoint returns 400 with message "El documento no tiene contenido para exportar"

### REQ-ONL-06: Dynamic Fields (Mail Merge)

`POST /api/documentos/{id}/online/fields` MUST return the set of merge fields available for the document: `fecha`, `numeroDocumento`, `remitente`, `destinatario`. The backend SHALL pre-populate these fields using the OnlyOffice Document Builder API into the template before the editor loads, replacing placeholder tokens with actual document values.

#### Scenario: Fields populated from document data

- GIVEN a Documento has Remitente="Area Legal", NroDocumentoOrigen="12345", and Formato.RES
- WHEN the template is prepared for editing
- THEN `{{remitente}}` is replaced with "Area Legal" and `{{numeroDocumento}}` with "12345"

#### Scenario: Fields endpoint returns available fields

- GIVEN an authenticated user opens a document
- WHEN `POST /api/documentos/{id}/online/fields` is called
- THEN the response includes `["fecha", "numeroDocumento", "remitente", "destinatario"]` with their resolved values

### REQ-ONL-07: Version History

`GET /api/documentos/{id}/online/versions` MUST return a list of `VersionDocumentoOnline` records with: número, fecha, usuario, tamaño. `POST /api/documentos/{id}/online/versions/{version}/restore` SHALL restore a specific version by copying its .docx as the current content, incrementing `versionActual`. Restore SHALL require `Administrador` role.

#### Scenario: List versions

- GIVEN a document with 3 saved versions
- WHEN `GET /api/documentos/{id}/online/versions` is called
- THEN 3 records are returned, ordered by version number descending

#### Scenario: Restore previous version

- GIVEN version 2 of a document exists and the user is Administrador
- WHEN `POST /api/documentos/{id}/online/versions/2/restore` is called
- THEN version 2 content becomes current and `versionActual` increments to 4

#### Scenario: Restore denied for non-admin

- GIVEN a user with role Usuario attempts restore
- WHEN `POST /api/documentos/{id}/online/versions/2/restore` is called
- THEN the endpoint returns 403

### REQ-ONL-08: Permissions

Users with role `Administrador`, `Usuario`, or `Operador` MUST be able to edit. All authenticated users SHALL be able to view and export. Only `Administrador` role MAY restore versions.

#### Scenario: Edit denied for non-authorized role

- GIVEN a user with role Invitado opens a document
- WHEN `GET /api/documentos/{id}/online/config` is called
- THEN `permissions.edit=false` and `editorConfig.mode=view`

#### Scenario: Export allowed for any authenticated user

- GIVEN any authenticated user
- WHEN `POST /api/documentos/{id}/online/export` is called
- THEN the export proceeds (subject to content availability)

### REQ-ONL-09: Auto-Attach Saved Document

After every successful save via the OnlyOffice callback, the .docx file MUST be stored as an `Adjunto` record on the parent `Documento` with `tipoAdjunto=DocumentoOnline` and `NombreArchivo` derived from the document correlative + version number.

#### Scenario: Adjunto created on save

- GIVEN a save callback is processed successfully
- WHEN the new version is persisted
- THEN an `Adjunto` record exists on the Documento with `tipoAdjunto=DocumentoOnline`

#### Scenario: Adjunto named by correlative and version

- GIVEN Documento has correlative "CORR-12345" and version 3 is saved
- WHEN the Adjunto is created
- THEN `NombreArchivo` is "CORR-12345-v3.docx"

## Acceptance Criteria

- [ ] `DocumentoOnline` entity created 1:1 when Documento.Formato has a configured template
- [ ] `GET /api/documentos/{id}/online/config` returns valid OnlyOffice JSON configuration
- [ ] `<DocumentEditor>` renders embedded OnlyOffice editor as 7th tab
- [ ] Save callback creates new version and Adjunto record; invalid JWT rejected
- [ ] PDF export returns PDF via OnlyOffice Conversion API
- [ ] Dynamic fields pre-populated from document data before editor loads
- [ ] Version history list and restore work; restore restricted to Admin
- [ ] Edit permission restricted to Admin/Usuario/Operador; view open to all authenticated
