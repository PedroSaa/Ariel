# email-integration Specification

## Purpose

IMAP/SMTP email integration — poll external mailboxes, classify incoming messages, link to Documento entities, and log polling activity for audit.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| EM-01 | EmailCuenta entity | Stores mailbox configuration: Id, Nombre, Email, ProtocoloImap (Host, Puerto, UsarSsl), Estado (Activa/Inactiva), CreadoEn. Multiple accounts allowed. | 1. Configure mailbox → EmailCuenta created 2. Inactive account skipped on poll |
| EM-02 | EmailMensaje entity | Incoming message: Id, EmailCuentaId, MessageId (external), Remitente, Destinatarios, Asunto, CuerpoHtml, FechaEnvio, FechaRecibido, Leido, CreadoEn. Deduplication by MessageId per account. | 1. New message → stored with unique MessageId 2. Duplicate MessageId → silently skipped |
| EM-03 | EmailClassificationRule entity | Auto-classification: Id, EmailCuentaId, Campo (Remitente/Asunto), Patron (regex), TipoDocumento (TipoFormato), Prioridad, Activo. Rules evaluated in priority order. First match wins. | 1. Rule matches → Documento created with matched TipoFormato 2. No rule match → Documento created with default format |
| EM-04 | EmailPollingLog entity | Polling audit log: Id, EmailCuentaId, InicioPoll, FinPoll, Recibidos, Procesados, Errores, ErrorMensaje. One log per poll cycle per account. | 1. Successful poll → log with counts 2. Error → log with ErrorMensaje |
| EM-05 | Poll mailboxes | BackgroundService polls all active EmailCuentas on configurable interval. Uses exponential backoff on transient failures. Per-account error isolation (one failure doesn't block others). | 1. Poll cycle processes all active accounts 2. Failing account logged, others processed 3. Transient error → retry with backoff |
| EM-06 | Email API | GET /api/email/cuentas — list accounts. POST /api/email/cuentas — create account. PUT /api/email/cuentas/{id} — update account. PUT /api/email/cuentas/{id}/toggle — activate/deactivate. GET /api/email/mensajes — list messages with filters. GET /api/email/mensajes/{id} — message detail. POST /api/email/mensajes/{id}/clasificar — manual classification. POST /api/email/mensajes/{id}/vincular — link to Documento. | 1. CRUD accounts 2. List with search/filter 3. Manual classify → Documento created 4. Link to existing Documento |
| EM-07 | Frontend EmailPage | UI at /email: account list + form, message list + detail + classification. Links to Documento detail. | 1. Account management 2. Message inbox with classification actions |

## Entities
EmailCuenta, EmailMensaje, EmailClassificationRule, EmailPollingLog

## Enums
EstadoEmailCuenta (Activa/Inactiva), ProtocoloEmail (Imap/Imaps), TipoReglaEmail, EstadoEmailMensaje

## Status
✅ Complete — Controller, CQRS, BackgroundService, Frontend, Tests
