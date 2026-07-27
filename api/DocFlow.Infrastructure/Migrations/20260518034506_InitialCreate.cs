using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "docflow");

            migrationBuilder.CreateTable(
                name: "archivadores",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    anio = table.Column<int>(type: "integer", nullable: false),
                    mes = table.Column<int>(type: "integer", nullable: false),
                    caja = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archivadores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categorias_documento",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    departamento_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias_documento", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "configuraciones_integracion",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    base_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    api_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuraciones_integracion", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "configuraciones_sistema",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clave = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    valor = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuraciones_sistema", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departamentos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departamentos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "email_cuentas",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    protocolo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    host = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    puerto = table.Column<int>(type: "integer", nullable: false),
                    usar_ssl = table.Column<bool>(type: "boolean", nullable: false),
                    usuario = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    credencial_protegida = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_cuentas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "estados_documento",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estados_documento", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "facturas",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    proveedor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    proveedor_nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    proveedor_rut_numero = table.Column<int>(type: "integer", nullable: true),
                    proveedor_rut_digito_verificador = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    folio = table.Column<int>(type: "integer", nullable: false),
                    tipo_dte = table.Column<int>(type: "integer", nullable: false),
                    monto_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    fecha_emision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_recepcion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    validacion_resultado = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    validado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    validado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    aprobado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    aprobado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    rechazado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rechazado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    motivo_rechazo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    fecha_pago = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pagado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pagado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: true),
                    contrato_referencia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_facturas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "formatos_documento",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_formatos_documento", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permisos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    grupo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    es_sistema = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permisos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "proveedores",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    rut_numero = table.Column<int>(type: "integer", nullable: false),
                    rut_digito_verificador = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    giro = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    direccion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    contacto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proveedores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "registros_auditoria",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entidad_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    detalle = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registros_auditoria", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "respaldos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tamanio_bytes = table.Column<long>(type: "bigint", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ruta = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_respaldos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "respaldos_config",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    intervalo_minutos = table.Column<int>(type: "integer", nullable: false),
                    habilitado = table.Column<bool>(type: "boolean", nullable: false),
                    max_backup_count = table.Column<int>(type: "integer", nullable: false),
                    retention_days = table.Column<int>(type: "integer", nullable: false),
                    output_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    timeout_minutos = table.Column<int>(type: "integer", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_respaldos_config", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "restore_logs",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    respaldo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mensaje_error = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_restore_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    es_sistema = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rrhh_horas_extras",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    funcionario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    hora_fin = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    cantidad_horas = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    motivo_rechazo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    aprobado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    aprobado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rechazado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    rechazado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_horas_extras", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rrhh_permisos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    solicitante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: false),
                    es_jornada_completa = table.Column<bool>(type: "boolean", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    hora_fin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    motivo_rechazo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    aprobado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    aprobado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rechazado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    rechazado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_permisos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "solicitudes_oirs",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    materia = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    codigo_seguimiento_anio = table.Column<int>(type: "integer", nullable: true),
                    codigo_seguimiento_secuencia = table.Column<int>(type: "integer", nullable: true),
                    solicitante_nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    solicitante_email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    solicitante_telefono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    unidad_destino = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    observacion_derivacion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    respuesta_oficial = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    referencia_documento_respuesta = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    derivado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    derivado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    respondido_por = table.Column<Guid>(type: "uuid", nullable: true),
                    respondido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cerrado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    cerrado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_solicitudes_oirs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "email_classification_rules",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cuenta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    valor = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    formato = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    departamento_destino_id = table.Column<Guid>(type: "uuid", nullable: true),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_classification_rules", x => x.id);
                    table.ForeignKey(
                        name: "FK_email_classification_rules_departamentos_departamento_desti~",
                        column: x => x.departamento_destino_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_email_classification_rules_email_cuentas_cuenta_id",
                        column: x => x.cuenta_id,
                        principalSchema: "docflow",
                        principalTable: "email_cuentas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "email_polling_logs",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cuenta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    iniciado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    finalizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    recibidos = table.Column<int>(type: "integer", nullable: false),
                    procesados = table.Column<int>(type: "integer", nullable: false),
                    errores = table.Column<int>(type: "integer", nullable: false),
                    error_mensaje = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_polling_logs", x => x.id);
                    table.ForeignKey(
                        name: "FK_email_polling_logs_email_cuentas_cuenta_id",
                        column: x => x.cuenta_id,
                        principalSchema: "docflow",
                        principalTable: "email_cuentas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "factura_historial",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    estado_nuevo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ocurrido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    detalle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    factura_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_factura_historial", x => x.id);
                    table.ForeignKey(
                        name: "FK_factura_historial_facturas_factura_id",
                        column: x => x.factura_id,
                        principalSchema: "docflow",
                        principalTable: "facturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "roles_permisos",
                schema: "docflow",
                columns: table => new
                {
                    rol_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permiso_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles_permisos", x => new { x.rol_id, x.permiso_id });
                    table.ForeignKey(
                        name: "FK_roles_permisos_permisos_permiso_id",
                        column: x => x.permiso_id,
                        principalSchema: "docflow",
                        principalTable: "permisos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_roles_permisos_roles_rol_id",
                        column: x => x.rol_id,
                        principalSchema: "docflow",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre_completo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    departamento_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rol_id = table.Column<Guid>(type: "uuid", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    refresh_token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    refresh_token_expiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    rut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    failed_login_attempts = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    locked_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_login = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mfa_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    mfa_secret_key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    claveunica_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                    table.ForeignKey(
                        name: "FK_usuarios_departamentos_departamento_id",
                        column: x => x.departamento_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_usuarios_roles_rol_id",
                        column: x => x.rol_id,
                        principalSchema: "docflow",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "rrhh_horas_extras_historial",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    estado_nuevo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ocurrido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    detalle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    horas_extra_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_horas_extras_historial", x => x.id);
                    table.ForeignKey(
                        name: "FK_rrhh_horas_extras_historial_rrhh_horas_extras_horas_extra_id",
                        column: x => x.horas_extra_id,
                        principalSchema: "docflow",
                        principalTable: "rrhh_horas_extras",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rrhh_permiso_historial",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    estado_nuevo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ocurrido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    detalle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    permiso_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_permiso_historial", x => x.id);
                    table.ForeignKey(
                        name: "FK_rrhh_permiso_historial_rrhh_permisos_permiso_id",
                        column: x => x.permiso_id,
                        principalSchema: "docflow",
                        principalTable: "rrhh_permisos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "oirs_historial",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    estado_nuevo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ocurrido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    detalle = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    solicitud_oirs_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_oirs_historial", x => x.id);
                    table.ForeignKey(
                        name: "FK_oirs_historial_solicitudes_oirs_solicitud_oirs_id",
                        column: x => x.solicitud_oirs_id,
                        principalSchema: "docflow",
                        principalTable: "solicitudes_oirs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "oirs_respuestas",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    texto_respuesta = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    referencia_documento = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    registrada_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    solicitud_oirs_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_oirs_respuestas", x => x.id);
                    table.ForeignKey(
                        name: "FK_oirs_respuestas_solicitudes_oirs_solicitud_oirs_id",
                        column: x => x.solicitud_oirs_id,
                        principalSchema: "docflow",
                        principalTable: "solicitudes_oirs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documentos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    correlativo = table.Column<int>(type: "integer", nullable: false),
                    numero = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_documento = table.Column<DateOnly>(type: "date", nullable: false),
                    formato = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    remitente = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    materia = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    prioridad = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    destacado = table.Column<bool>(type: "boolean", nullable: false),
                    esta_eliminado = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    es_externo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    destinatario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    departamento_destino_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documentos", x => x.id);
                    table.ForeignKey(
                        name: "FK_documentos_departamentos_departamento_destino_id",
                        column: x => x.departamento_destino_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_documentos_usuarios_creado_por",
                        column: x => x.creado_por,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_documentos_usuarios_destinatario_id",
                        column: x => x.destinatario_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "expedientes",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero_expediente = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    tipo_expediente = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_cierre = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    departamento_id = table.Column<Guid>(type: "uuid", nullable: true),
                    responsable_id = table.Column<Guid>(type: "uuid", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expedientes", x => x.id);
                    table.ForeignKey(
                        name: "FK_expedientes_departamentos_departamento_id",
                        column: x => x.departamento_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_expedientes_usuarios_responsable_id",
                        column: x => x.responsable_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "marcajes",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empleado_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_hora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_local = table.Column<DateOnly>(type: "date", nullable: false),
                    departamento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ubicacion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    registrado_por = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_marcajes", x => x.id);
                    table.ForeignKey(
                        name: "FK_marcajes_departamentos_departamento_id",
                        column: x => x.departamento_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_marcajes_usuarios_empleado_id",
                        column: x => x.empleado_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_marcajes_usuarios_registrado_por",
                        column: x => x.registrado_por,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "prestamos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    archivador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_prestamo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_devolucion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    observacion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prestamos", x => x.id);
                    table.ForeignKey(
                        name: "FK_prestamos_archivadores_archivador_id",
                        column: x => x.archivador_id,
                        principalSchema: "docflow",
                        principalTable: "archivadores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_prestamos_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reportes",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    filtros = table.Column<string>(type: "text", nullable: false),
                    fecha_generacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    generado_por_id = table.Column<Guid>(type: "uuid", nullable: false),
                    formato_exportacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    archivo_ruta = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reportes", x => x.id);
                    table.ForeignKey(
                        name: "FK_reportes_usuarios_generado_por_id",
                        column: x => x.generado_por_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "adjuntos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre_archivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    tamano = table.Column<long>(type: "bigint", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    contenido_bytes = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adjuntos", x => x.id);
                    table.ForeignKey(
                        name: "FK_adjuntos_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contenidos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bytes = table.Column<byte[]>(type: "bytea", nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contenidos", x => x.id);
                    table.ForeignKey(
                        name: "FK_contenidos_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "doc_digital_documentos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    doc_digital_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    cite = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_ultima_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_digital_documentos", x => x.id);
                    table.ForeignKey(
                        name: "FK_doc_digital_documentos_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documentos_online",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plantilla_ruta = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    contenido_estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    version_actual = table.Column<int>(type: "integer", nullable: false),
                    editado_por_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_edicion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documentos_online", x => x.id);
                    table.ForeignKey(
                        name: "FK_documentos_online_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documentos_online_usuarios_editado_por_id",
                        column: x => x.editado_por_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "email_mensajes",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cuenta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_id = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    remitente = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    asunto = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    body_preview = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    recibido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tiene_adjuntos = table.Column<bool>(type: "boolean", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formato_clasificado = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    departamento_destino_id = table.Column<Guid>(type: "uuid", nullable: true),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: true),
                    error_mensaje = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_mensajes", x => x.id);
                    table.ForeignKey(
                        name: "FK_email_mensajes_departamentos_departamento_destino_id",
                        column: x => x.departamento_destino_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_email_mensajes_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_email_mensajes_email_cuentas_cuenta_id",
                        column: x => x.cuenta_id,
                        principalSchema: "docflow",
                        principalTable: "email_cuentas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "firma_tickets",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_ticket_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    solicitado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_solicitud = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_validacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    observacion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_firma_tickets", x => x.id);
                    table.ForeignKey(
                        name: "FK_firma_tickets_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "movimientos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    observacion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    destinatario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_movimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos", x => x.id);
                    table.ForeignKey(
                        name: "FK_movimientos_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "observaciones",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    texto = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_observaciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_observaciones_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "referencias",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_referenciado_id = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_referencias", x => x.id);
                    table.ForeignKey(
                        name: "FK_referencias_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tareas",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    completada = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tareas", x => x.id);
                    table.ForeignKey(
                        name: "FK_tareas_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bitacora_expedientes",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    detalle = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    entidad_afectada = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    entidad_id = table.Column<Guid>(type: "uuid", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bitacora_expedientes", x => x.id);
                    table.ForeignKey(
                        name: "FK_bitacora_expedientes_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "docflow",
                        principalTable: "expedientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bitacora_expedientes_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "expediente_documentos",
                schema: "docflow",
                columns: table => new
                {
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_agregado = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    agregado_por_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expediente_documentos", x => new { x.expediente_id, x.documento_id });
                    table.ForeignKey(
                        name: "FK_expediente_documentos_documentos_documento_id",
                        column: x => x.documento_id,
                        principalSchema: "docflow",
                        principalTable: "documentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_expediente_documentos_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "docflow",
                        principalTable: "expedientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_expediente_documentos_usuarios_agregado_por_id",
                        column: x => x.agregado_por_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hitos",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    completado = table.Column<bool>(type: "boolean", nullable: false),
                    parent_hito_id = table.Column<Guid>(type: "uuid", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hitos", x => x.id);
                    table.ForeignKey(
                        name: "FK_hitos_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "docflow",
                        principalTable: "expedientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_hitos_hitos_parent_hito_id",
                        column: x => x.parent_hito_id,
                        principalSchema: "docflow",
                        principalTable: "hitos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tarea_expedientes",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    expediente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    asignado_a_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_vencimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completada = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_completado = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completado_por_id = table.Column<Guid>(type: "uuid", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarea_expedientes", x => x.id);
                    table.ForeignKey(
                        name: "FK_tarea_expedientes_expedientes_expediente_id",
                        column: x => x.expediente_id,
                        principalSchema: "docflow",
                        principalTable: "expedientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tarea_expedientes_usuarios_asignado_a_id",
                        column: x => x.asignado_a_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tarea_expedientes_usuarios_completado_por_id",
                        column: x => x.completado_por_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "versiones_documento_online",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_online_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_numero = table.Column<int>(type: "integer", nullable: false),
                    contenido_ruta = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    tamano_bytes = table.Column<long>(type: "bigint", nullable: false),
                    creado_por_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versiones_documento_online", x => x.id);
                    table.ForeignKey(
                        name: "FK_versiones_documento_online_documentos_online_documento_onli~",
                        column: x => x.documento_online_id,
                        principalSchema: "docflow",
                        principalTable: "documentos_online",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_versiones_documento_online_usuarios_creado_por_id",
                        column: x => x.creado_por_id,
                        principalSchema: "docflow",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_adjuntos_documento_id",
                schema: "docflow",
                table: "adjuntos",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_archivadores_anio",
                schema: "docflow",
                table: "archivadores",
                column: "anio");

            migrationBuilder.CreateIndex(
                name: "IX_archivadores_anio_mes_caja",
                schema: "docflow",
                table: "archivadores",
                columns: new[] { "anio", "mes", "caja" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_archivadores_estado",
                schema: "docflow",
                table: "archivadores",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_archivadores_mes",
                schema: "docflow",
                table: "archivadores",
                column: "mes");

            migrationBuilder.CreateIndex(
                name: "IX_bitacora_expedientes_expediente_id",
                schema: "docflow",
                table: "bitacora_expedientes",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_bitacora_expedientes_expediente_id_fecha",
                schema: "docflow",
                table: "bitacora_expedientes",
                columns: new[] { "expediente_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_bitacora_expedientes_fecha",
                schema: "docflow",
                table: "bitacora_expedientes",
                column: "fecha");

            migrationBuilder.CreateIndex(
                name: "IX_bitacora_expedientes_usuario_id",
                schema: "docflow",
                table: "bitacora_expedientes",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_configuraciones_sistema_clave",
                schema: "docflow",
                table: "configuraciones_sistema",
                column: "clave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contenidos_documento_id",
                schema: "docflow",
                table: "contenidos",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_departamentos_codigo",
                schema: "docflow",
                table: "departamentos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_doc_digital_documentos_doc_digital_id",
                schema: "docflow",
                table: "doc_digital_documentos",
                column: "doc_digital_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_doc_digital_documentos_documento_id",
                schema: "docflow",
                table: "doc_digital_documentos",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_digital_documentos_estado",
                schema: "docflow",
                table: "doc_digital_documentos",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_correlativo",
                schema: "docflow",
                table: "documentos",
                column: "correlativo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_documentos_creado_por",
                schema: "docflow",
                table: "documentos",
                column: "creado_por");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_departamento_destino_id",
                schema: "docflow",
                table: "documentos",
                column: "departamento_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_destinatario_id",
                schema: "docflow",
                table: "documentos",
                column: "destinatario_id");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_estado",
                schema: "docflow",
                table: "documentos",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_fecha_documento",
                schema: "docflow",
                table: "documentos",
                column: "fecha_documento");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_online_documento_id",
                schema: "docflow",
                table: "documentos_online",
                column: "documento_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_documentos_online_editado_por_id",
                schema: "docflow",
                table: "documentos_online",
                column: "editado_por_id");

            migrationBuilder.CreateIndex(
                name: "IX_email_classification_rules_activa",
                schema: "docflow",
                table: "email_classification_rules",
                column: "activa");

            migrationBuilder.CreateIndex(
                name: "IX_email_classification_rules_cuenta_id_orden",
                schema: "docflow",
                table: "email_classification_rules",
                columns: new[] { "cuenta_id", "orden" });

            migrationBuilder.CreateIndex(
                name: "IX_email_classification_rules_departamento_destino_id",
                schema: "docflow",
                table: "email_classification_rules",
                column: "departamento_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_email_cuentas_estado",
                schema: "docflow",
                table: "email_cuentas",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_email_cuentas_usuario",
                schema: "docflow",
                table: "email_cuentas",
                column: "usuario");

            migrationBuilder.CreateIndex(
                name: "IX_email_mensajes_cuenta_id_message_id",
                schema: "docflow",
                table: "email_mensajes",
                columns: new[] { "cuenta_id", "message_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_email_mensajes_departamento_destino_id",
                schema: "docflow",
                table: "email_mensajes",
                column: "departamento_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_email_mensajes_documento_id",
                schema: "docflow",
                table: "email_mensajes",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_email_mensajes_estado",
                schema: "docflow",
                table: "email_mensajes",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_email_mensajes_recibido_en",
                schema: "docflow",
                table: "email_mensajes",
                column: "recibido_en");

            migrationBuilder.CreateIndex(
                name: "IX_email_polling_logs_cuenta_id",
                schema: "docflow",
                table: "email_polling_logs",
                column: "cuenta_id");

            migrationBuilder.CreateIndex(
                name: "IX_email_polling_logs_iniciado_en",
                schema: "docflow",
                table: "email_polling_logs",
                column: "iniciado_en");

            migrationBuilder.CreateIndex(
                name: "IX_expediente_documentos_agregado_por_id",
                schema: "docflow",
                table: "expediente_documentos",
                column: "agregado_por_id");

            migrationBuilder.CreateIndex(
                name: "IX_expediente_documentos_documento_id",
                schema: "docflow",
                table: "expediente_documentos",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_expediente_documentos_expediente_id_documento_id",
                schema: "docflow",
                table: "expediente_documentos",
                columns: new[] { "expediente_id", "documento_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_expedientes_departamento_id",
                schema: "docflow",
                table: "expedientes",
                column: "departamento_id");

            migrationBuilder.CreateIndex(
                name: "IX_expedientes_estado",
                schema: "docflow",
                table: "expedientes",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_expedientes_fecha_creacion",
                schema: "docflow",
                table: "expedientes",
                column: "fecha_creacion");

            migrationBuilder.CreateIndex(
                name: "IX_expedientes_numero_expediente",
                schema: "docflow",
                table: "expedientes",
                column: "numero_expediente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_expedientes_responsable_id",
                schema: "docflow",
                table: "expedientes",
                column: "responsable_id");

            migrationBuilder.CreateIndex(
                name: "IX_factura_historial_factura_id",
                schema: "docflow",
                table: "factura_historial",
                column: "factura_id");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_estado",
                schema: "docflow",
                table: "facturas",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_expediente_id",
                schema: "docflow",
                table: "facturas",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_fecha_recepcion",
                schema: "docflow",
                table: "facturas",
                column: "fecha_recepcion");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_proveedor_id_tipo_dte_folio",
                schema: "docflow",
                table: "facturas",
                columns: new[] { "proveedor_id", "tipo_dte", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_facturas_proveedor_nombre",
                schema: "docflow",
                table: "facturas",
                column: "proveedor_nombre");

            migrationBuilder.CreateIndex(
                name: "ix_firma_tickets_documento_id",
                schema: "docflow",
                table: "firma_tickets",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "ix_firma_tickets_estado",
                schema: "docflow",
                table: "firma_tickets",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "ix_firma_tickets_solicitado_por",
                schema: "docflow",
                table: "firma_tickets",
                column: "solicitado_por");

            migrationBuilder.CreateIndex(
                name: "IX_hitos_expediente_id",
                schema: "docflow",
                table: "hitos",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_hitos_expediente_id_orden",
                schema: "docflow",
                table: "hitos",
                columns: new[] { "expediente_id", "orden" });

            migrationBuilder.CreateIndex(
                name: "IX_hitos_parent_hito_id",
                schema: "docflow",
                table: "hitos",
                column: "parent_hito_id");

            migrationBuilder.CreateIndex(
                name: "IX_marcajes_departamento_id_fecha_local",
                schema: "docflow",
                table: "marcajes",
                columns: new[] { "departamento_id", "fecha_local" });

            migrationBuilder.CreateIndex(
                name: "IX_marcajes_empleado_id_fecha_hora",
                schema: "docflow",
                table: "marcajes",
                columns: new[] { "empleado_id", "fecha_hora" });

            migrationBuilder.CreateIndex(
                name: "IX_marcajes_empleado_id_fecha_local",
                schema: "docflow",
                table: "marcajes",
                columns: new[] { "empleado_id", "fecha_local" });

            migrationBuilder.CreateIndex(
                name: "IX_marcajes_registrado_por",
                schema: "docflow",
                table: "marcajes",
                column: "registrado_por");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_documento_id",
                schema: "docflow",
                table: "movimientos",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_observaciones_documento_id",
                schema: "docflow",
                table: "observaciones",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_oirs_historial_solicitud_oirs_id_ocurrido_en",
                schema: "docflow",
                table: "oirs_historial",
                columns: new[] { "solicitud_oirs_id", "ocurrido_en" });

            migrationBuilder.CreateIndex(
                name: "IX_oirs_respuestas_solicitud_oirs_id_registrada_en",
                schema: "docflow",
                table: "oirs_respuestas",
                columns: new[] { "solicitud_oirs_id", "registrada_en" });

            migrationBuilder.CreateIndex(
                name: "IX_permisos_grupo",
                schema: "docflow",
                table: "permisos",
                column: "grupo");

            migrationBuilder.CreateIndex(
                name: "IX_permisos_nombre",
                schema: "docflow",
                table: "permisos",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_prestamos_archivador_id",
                schema: "docflow",
                table: "prestamos",
                column: "archivador_id");

            migrationBuilder.CreateIndex(
                name: "IX_prestamos_fecha_prestamo",
                schema: "docflow",
                table: "prestamos",
                column: "fecha_prestamo");

            migrationBuilder.CreateIndex(
                name: "IX_prestamos_usuario_id",
                schema: "docflow",
                table: "prestamos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_referencias_documento_id",
                schema: "docflow",
                table: "referencias",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_registros_auditoria_usuario_id_creado_en",
                schema: "docflow",
                table: "registros_auditoria",
                columns: new[] { "usuario_id", "creado_en" });

            migrationBuilder.CreateIndex(
                name: "IX_reportes_fecha_generacion",
                schema: "docflow",
                table: "reportes",
                column: "fecha_generacion");

            migrationBuilder.CreateIndex(
                name: "IX_reportes_generado_por_id",
                schema: "docflow",
                table: "reportes",
                column: "generado_por_id");

            migrationBuilder.CreateIndex(
                name: "IX_roles_nombre",
                schema: "docflow",
                table: "roles",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_roles_permisos_permiso_id",
                schema: "docflow",
                table: "roles_permisos",
                column: "permiso_id");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_horas_extras_estado",
                schema: "docflow",
                table: "rrhh_horas_extras",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_horas_extras_fecha",
                schema: "docflow",
                table: "rrhh_horas_extras",
                column: "fecha");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_horas_extras_funcionario_id",
                schema: "docflow",
                table: "rrhh_horas_extras",
                column: "funcionario_id");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_horas_extras_funcionario_id_estado",
                schema: "docflow",
                table: "rrhh_horas_extras",
                columns: new[] { "funcionario_id", "estado" });

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_horas_extras_historial_horas_extra_id",
                schema: "docflow",
                table: "rrhh_horas_extras_historial",
                column: "horas_extra_id");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_permiso_historial_permiso_id",
                schema: "docflow",
                table: "rrhh_permiso_historial",
                column: "permiso_id");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_permisos_estado",
                schema: "docflow",
                table: "rrhh_permisos",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_permisos_fecha_inicio",
                schema: "docflow",
                table: "rrhh_permisos",
                column: "fecha_inicio");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_permisos_solicitante_id",
                schema: "docflow",
                table: "rrhh_permisos",
                column: "solicitante_id");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_permisos_solicitante_id_estado",
                schema: "docflow",
                table: "rrhh_permisos",
                columns: new[] { "solicitante_id", "estado" });

            migrationBuilder.CreateIndex(
                name: "IX_solicitudes_oirs_codigo_seguimiento_anio_codigo_seguimiento~",
                schema: "docflow",
                table: "solicitudes_oirs",
                columns: new[] { "codigo_seguimiento_anio", "codigo_seguimiento_secuencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_solicitudes_oirs_creado_en",
                schema: "docflow",
                table: "solicitudes_oirs",
                column: "creado_en");

            migrationBuilder.CreateIndex(
                name: "IX_solicitudes_oirs_estado",
                schema: "docflow",
                table: "solicitudes_oirs",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_solicitudes_oirs_materia",
                schema: "docflow",
                table: "solicitudes_oirs",
                column: "materia");

            migrationBuilder.CreateIndex(
                name: "IX_solicitudes_oirs_unidad_destino",
                schema: "docflow",
                table: "solicitudes_oirs",
                column: "unidad_destino");

            migrationBuilder.CreateIndex(
                name: "IX_tarea_expedientes_asignado_a_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "asignado_a_id");

            migrationBuilder.CreateIndex(
                name: "IX_tarea_expedientes_completado_por_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "completado_por_id");

            migrationBuilder.CreateIndex(
                name: "IX_tarea_expedientes_expediente_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "expediente_id");

            migrationBuilder.CreateIndex(
                name: "IX_tarea_expedientes_fecha_vencimiento",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "fecha_vencimiento");

            migrationBuilder.CreateIndex(
                name: "IX_tareas_documento_id",
                schema: "docflow",
                table: "tareas",
                column: "documento_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_departamento_id",
                schema: "docflow",
                table: "usuarios",
                column: "departamento_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_email",
                schema: "docflow",
                table: "usuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_rol_id",
                schema: "docflow",
                table: "usuarios",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "IX_versiones_documento_online_creado_por_id",
                schema: "docflow",
                table: "versiones_documento_online",
                column: "creado_por_id");

            migrationBuilder.CreateIndex(
                name: "IX_versiones_documento_online_documento_online_id",
                schema: "docflow",
                table: "versiones_documento_online",
                column: "documento_online_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "adjuntos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "bitacora_expedientes",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "categorias_documento",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "configuraciones_integracion",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "configuraciones_sistema",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "contenidos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "doc_digital_documentos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "email_classification_rules",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "email_mensajes",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "email_polling_logs",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "estados_documento",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "expediente_documentos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "factura_historial",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "firma_tickets",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "formatos_documento",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "hitos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "marcajes",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "movimientos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "observaciones",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "oirs_historial",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "oirs_respuestas",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "prestamos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "proveedores",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "referencias",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "registros_auditoria",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "reportes",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "respaldos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "respaldos_config",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "restore_logs",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "roles_permisos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "rrhh_horas_extras_historial",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "rrhh_permiso_historial",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "tarea_expedientes",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "tareas",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "versiones_documento_online",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "email_cuentas",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "facturas",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "solicitudes_oirs",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "archivadores",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "permisos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "rrhh_horas_extras",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "rrhh_permisos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "expedientes",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "documentos_online",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "documentos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "usuarios",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "departamentos",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "roles",
                schema: "docflow");
        }
    }
}
