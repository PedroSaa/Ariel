### Arquitectura

**Stack confirmado:**
- Frontend: React 19
- Backend: .NET 9 (REST API)
- Database: SQL Server (producción) + PostgreSQL (desarrollo)

**Arquitectura split:**
- Frontend (React) → REST API → Backend (.NET 9) → Base de datos
- Solo presentación e interacción en frontend
- Lógica de negocio, persistencia e integraciones en backend

**Clean Architecture (.NET 9) dentro del Backend:**
- **Domain**: Entities, interfaces, value objects
- **Application**: Casos de uso, servicios
- **Infrastructure**: EF Core, integraciones externas
- **Api**: Controllers REST

---