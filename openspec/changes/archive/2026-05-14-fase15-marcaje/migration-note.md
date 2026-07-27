# Migration note: fase15-marcaje

- No se generó migración en esta fase por restricción explícita del apply.
- Cuando vuelva a estar disponible la ejecución de build/verify, crear la migración para `docflow.marcajes` desde `api/DocFlow.Infrastructure`.
- Verificar después que la migración incluya tabla, FKs e índices para `(empleado_id, fecha_local)`, `(departamento_id, fecha_local)` y `(empleado_id, fecha_hora desc)`.
- Ejecutar la validación de la migración recién en verify; no quedó automatizada en este PR slice.
