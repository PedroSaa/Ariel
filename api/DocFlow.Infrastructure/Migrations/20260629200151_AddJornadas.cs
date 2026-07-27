using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJornadas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rrhh_jornadas",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                    tolerancia_atraso_minutos = table.Column<int>(type: "integer", nullable: false),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_jornadas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rrhh_jornada_bloques",
                schema: "docflow",
                columns: table => new
                {
                    dia_semana = table.Column<int>(type: "integer", nullable: false),
                    jornada_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    hora_fin = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    minutos_colacion = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_jornada_bloques", x => new { x.jornada_id, x.dia_semana });
                    table.ForeignKey(
                        name: "FK_rrhh_jornada_bloques_rrhh_jornadas_jornada_id",
                        column: x => x.jornada_id,
                        principalSchema: "docflow",
                        principalTable: "rrhh_jornadas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_jornadas_activa",
                schema: "docflow",
                table: "rrhh_jornadas",
                column: "activa");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_jornadas_nombre",
                schema: "docflow",
                table: "rrhh_jornadas",
                column: "nombre");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_jornadas_nombre_activa",
                schema: "docflow",
                table: "rrhh_jornadas",
                columns: new[] { "nombre", "activa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rrhh_jornada_bloques",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "rrhh_jornadas",
                schema: "docflow");
        }
    }
}
