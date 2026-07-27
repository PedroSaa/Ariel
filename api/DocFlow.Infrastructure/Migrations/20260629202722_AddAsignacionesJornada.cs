using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAsignacionesJornada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rrhh_jornada_asignaciones",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    jornada_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nivel = table.Column<int>(type: "integer", nullable: false),
                    destino_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_desde = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_hasta = table.Column<DateOnly>(type: "date", nullable: true),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rrhh_jornada_asignaciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_rrhh_jornada_asignaciones_rrhh_jornadas_jornada_id",
                        column: x => x.jornada_id,
                        principalSchema: "docflow",
                        principalTable: "rrhh_jornadas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_jornada_asignaciones_jornada_id",
                schema: "docflow",
                table: "rrhh_jornada_asignaciones",
                column: "jornada_id");

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_jornada_asignaciones_nivel_destino",
                schema: "docflow",
                table: "rrhh_jornada_asignaciones",
                columns: new[] { "nivel", "destino_id" });

            migrationBuilder.CreateIndex(
                name: "IX_rrhh_jornada_asignaciones_nivel_destino_desde",
                schema: "docflow",
                table: "rrhh_jornada_asignaciones",
                columns: new[] { "nivel", "destino_id", "fecha_desde" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rrhh_jornada_asignaciones",
                schema: "docflow");
        }
    }
}
