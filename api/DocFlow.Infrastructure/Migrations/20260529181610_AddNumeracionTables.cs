using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNumeracionTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "contadores_numeracion",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_contador = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    org_dep_cod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nivel_cod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tipo_cod = table.Column<int>(type: "integer", nullable: true),
                    df_tipo = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    periodicidad = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "CONTINUO"),
                    periodo_ref = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    ultimo_valor = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contadores_numeracion", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "plantillas_numeracion",
                schema: "docflow",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    descripcion = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    patron = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plantillas_numeracion", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "uq_contador",
                schema: "docflow",
                table: "contadores_numeracion",
                columns: new[] { "codigo_contador", "org_dep_cod", "nivel_cod", "tipo_cod", "df_tipo", "periodo_ref" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contadores_numeracion",
                schema: "docflow");

            migrationBuilder.DropTable(
                name: "plantillas_numeracion",
                schema: "docflow");
        }
    }
}
