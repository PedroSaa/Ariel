using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    [DbContext(typeof(DocFlowDbContext))]
    [Migration("20260524000000_ReplaceUsuarioWithSePersonalSeUsuari")]
    public partial class ReplaceUsuarioWithSePersonalSeUsuari : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "docflow");

            migrationBuilder.CreateTable(
                name: "sepersonal",
                schema: "docflow",
                columns: table => new
                {
                    usucod = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    nombres = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    rut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    direccion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sepersonal", x => x.usucod);
                });

            migrationBuilder.CreateTable(
                name: "seusuari",
                schema: "docflow",
                columns: table => new
                {
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usucod = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    rol_id = table.Column<Guid>(type: "uuid", nullable: true),
                    departamento_id = table.Column<Guid>(type: "uuid", nullable: true),
                    password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    refresh_token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    refresh_token_expiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    auth_session_version = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    mfa_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    mfa_secret_key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    claveunica_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    estado_cuenta = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    intentos_fallidos = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    bloqueado_hasta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ultimo_acceso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_seusuari", x => x.usuario_id);
                    table.ForeignKey(
                        name: "FK_seusuari_sepersonal_usucod",
                        column: x => x.usucod,
                        principalSchema: "docflow",
                        principalTable: "sepersonal",
                        principalColumn: "usucod",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_seusuari_departamentos_departamento_id",
                        column: x => x.departamento_id,
                        principalSchema: "docflow",
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_seusuari_roles_rol_id",
                        column: x => x.rol_id,
                        principalSchema: "docflow",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sepersonal_correo",
                schema: "docflow",
                table: "sepersonal",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sepersonal_rut",
                schema: "docflow",
                table: "sepersonal",
                column: "rut",
                unique: true,
                filter: "rut IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_seusuari_departamento_id",
                schema: "docflow",
                table: "seusuari",
                column: "departamento_id");

            migrationBuilder.CreateIndex(
                name: "IX_seusuari_rol_id",
                schema: "docflow",
                table: "seusuari",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "IX_seusuari_usucod",
                schema: "docflow",
                table: "seusuari",
                column: "usucod",
                unique: true);

            var legacySeedSql = LegacyUsuarioMigrationSql.BuildSeedSql(ActiveProvider);
            if (!string.IsNullOrWhiteSpace(legacySeedSql))
                migrationBuilder.Sql(legacySeedSql);

            migrationBuilder.DropForeignKey(
                name: "FK_bitacora_expedientes_usuarios_usuario_id",
                schema: "docflow",
                table: "bitacora_expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_usuarios_creado_por",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_usuarios_destinatario_id",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_online_usuarios_editado_por_id",
                schema: "docflow",
                table: "documentos_online");

            migrationBuilder.DropForeignKey(
                name: "FK_expediente_documentos_usuarios_agregado_por_id",
                schema: "docflow",
                table: "expediente_documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_expedientes_usuarios_responsable_id",
                schema: "docflow",
                table: "expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_marcajes_usuarios_empleado_id",
                schema: "docflow",
                table: "marcajes");

            migrationBuilder.DropForeignKey(
                name: "FK_marcajes_usuarios_registrado_por",
                schema: "docflow",
                table: "marcajes");

            migrationBuilder.DropForeignKey(
                name: "FK_prestamos_usuarios_usuario_id",
                schema: "docflow",
                table: "prestamos");

            migrationBuilder.DropForeignKey(
                name: "FK_reportes_usuarios_generado_por_id",
                schema: "docflow",
                table: "reportes");

            migrationBuilder.DropForeignKey(
                name: "FK_tarea_expedientes_usuarios_asignado_a_id",
                schema: "docflow",
                table: "tarea_expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_tarea_expedientes_usuarios_completado_por_id",
                schema: "docflow",
                table: "tarea_expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_versiones_documento_online_usuarios_creado_por_id",
                schema: "docflow",
                table: "versiones_documento_online");

            migrationBuilder.AddForeignKey(
                name: "FK_bitacora_expedientes_seusuari_usuario_id",
                schema: "docflow",
                table: "bitacora_expedientes",
                column: "usuario_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_seusuari_creado_por",
                schema: "docflow",
                table: "documentos",
                column: "creado_por",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_seusuari_destinatario_id",
                schema: "docflow",
                table: "documentos",
                column: "destinatario_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_online_seusuari_editado_por_id",
                schema: "docflow",
                table: "documentos_online",
                column: "editado_por_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_expediente_documentos_seusuari_agregado_por_id",
                schema: "docflow",
                table: "expediente_documentos",
                column: "agregado_por_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_expedientes_seusuari_responsable_id",
                schema: "docflow",
                table: "expedientes",
                column: "responsable_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_marcajes_seusuari_empleado_id",
                schema: "docflow",
                table: "marcajes",
                column: "empleado_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_marcajes_seusuari_registrado_por",
                schema: "docflow",
                table: "marcajes",
                column: "registrado_por",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_prestamos_seusuari_usuario_id",
                schema: "docflow",
                table: "prestamos",
                column: "usuario_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_reportes_seusuari_generado_por_id",
                schema: "docflow",
                table: "reportes",
                column: "generado_por_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tarea_expedientes_seusuari_asignado_a_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "asignado_a_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tarea_expedientes_seusuari_completado_por_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "completado_por_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_versiones_documento_online_seusuari_creado_por_id",
                schema: "docflow",
                table: "versiones_documento_online",
                column: "creado_por_id",
                principalSchema: "docflow",
                principalTable: "seusuari",
                principalColumn: "usuario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropTable(
                name: "usuarios",
                schema: "docflow");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "docflow");

            migrationBuilder.CreateTable(
                name: "usuarios",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre_completo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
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
                    claveunica_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    auth_session_version = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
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

            migrationBuilder.Sql(LegacyUsuarioMigrationSql.BuildRestoreSql(ActiveProvider));

            migrationBuilder.DropForeignKey(
                name: "FK_bitacora_expedientes_seusuari_usuario_id",
                schema: "docflow",
                table: "bitacora_expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_seusuari_creado_por",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_seusuari_destinatario_id",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_online_seusuari_editado_por_id",
                schema: "docflow",
                table: "documentos_online");

            migrationBuilder.DropForeignKey(
                name: "FK_expediente_documentos_seusuari_agregado_por_id",
                schema: "docflow",
                table: "expediente_documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_expedientes_seusuari_responsable_id",
                schema: "docflow",
                table: "expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_marcajes_seusuari_empleado_id",
                schema: "docflow",
                table: "marcajes");

            migrationBuilder.DropForeignKey(
                name: "FK_marcajes_seusuari_registrado_por",
                schema: "docflow",
                table: "marcajes");

            migrationBuilder.DropForeignKey(
                name: "FK_prestamos_seusuari_usuario_id",
                schema: "docflow",
                table: "prestamos");

            migrationBuilder.DropForeignKey(
                name: "FK_reportes_seusuari_generado_por_id",
                schema: "docflow",
                table: "reportes");

            migrationBuilder.DropForeignKey(
                name: "FK_tarea_expedientes_seusuari_asignado_a_id",
                schema: "docflow",
                table: "tarea_expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_tarea_expedientes_seusuari_completado_por_id",
                schema: "docflow",
                table: "tarea_expedientes");

            migrationBuilder.DropForeignKey(
                name: "FK_versiones_documento_online_seusuari_creado_por_id",
                schema: "docflow",
                table: "versiones_documento_online");

            migrationBuilder.DropTable(
                name: "seusuari",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "sepersonal",
                schema: "docflow");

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

            migrationBuilder.AddForeignKey(
                name: "FK_bitacora_expedientes_usuarios_usuario_id",
                schema: "docflow",
                table: "bitacora_expedientes",
                column: "usuario_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_usuarios_creado_por",
                schema: "docflow",
                table: "documentos",
                column: "creado_por",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_usuarios_destinatario_id",
                schema: "docflow",
                table: "documentos",
                column: "destinatario_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_online_usuarios_editado_por_id",
                schema: "docflow",
                table: "documentos_online",
                column: "editado_por_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_expediente_documentos_usuarios_agregado_por_id",
                schema: "docflow",
                table: "expediente_documentos",
                column: "agregado_por_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_expedientes_usuarios_responsable_id",
                schema: "docflow",
                table: "expedientes",
                column: "responsable_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_marcajes_usuarios_empleado_id",
                schema: "docflow",
                table: "marcajes",
                column: "empleado_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_marcajes_usuarios_registrado_por",
                schema: "docflow",
                table: "marcajes",
                column: "registrado_por",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_prestamos_usuarios_usuario_id",
                schema: "docflow",
                table: "prestamos",
                column: "usuario_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_reportes_usuarios_generado_por_id",
                schema: "docflow",
                table: "reportes",
                column: "generado_por_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tarea_expedientes_usuarios_asignado_a_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "asignado_a_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tarea_expedientes_usuarios_completado_por_id",
                schema: "docflow",
                table: "tarea_expedientes",
                column: "completado_por_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_versiones_documento_online_usuarios_creado_por_id",
                schema: "docflow",
                table: "versiones_documento_online",
                column: "creado_por_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
