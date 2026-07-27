using System;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    [DbContext(typeof(DocFlowDbContext))]
    [Migration("20260525090000_RenameDepartamentoColumnsAndAddUniqueIndexes")]
    public partial class RenameDepartamentoColumnsAndAddUniqueIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "id",
                schema: "docflow",
                table: "departamentos",
                newName: "id_departamento");

            migrationBuilder.RenameColumn(
                name: "codigo",
                schema: "docflow",
                table: "departamentos",
                newName: "nivcod");

            migrationBuilder.DropIndex(
                name: "IX_departamentos_codigo",
                schema: "docflow",
                table: "departamentos");

            if (ActiveProvider.Contains("Npgsql", StringComparison.OrdinalIgnoreCase))
            {
                migrationBuilder.Sql("""
                    ALTER TABLE docflow.departamentos
                    ADD COLUMN nombre_normalizado text GENERATED ALWAYS AS (upper(btrim(nombre))) STORED;
                    """);

                migrationBuilder.Sql("""
                    ALTER TABLE docflow.departamentos
                    ADD COLUMN nivcod_normalizado text GENERATED ALWAYS AS (upper(btrim(nivcod))) STORED;
                    """);

                migrationBuilder.Sql("""
                    CREATE UNIQUE INDEX "IX_departamentos_nombre_ci"
                    ON docflow.departamentos (nombre_normalizado);
                    """);

                migrationBuilder.Sql("""
                    CREATE UNIQUE INDEX "IX_departamentos_nivcod_ci"
                    ON docflow.departamentos (nivcod_normalizado);
                    """);
            }
            else if (ActiveProvider.Contains("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                migrationBuilder.Sql("""
                    ALTER TABLE [docflow].[departamentos]
                    ADD [nombre_normalizado] AS UPPER(LTRIM(RTRIM([nombre]))) PERSISTED,
                        [nivcod_normalizado] AS UPPER(LTRIM(RTRIM([nivcod]))) PERSISTED;
                    """);

                migrationBuilder.Sql("""
                    CREATE UNIQUE INDEX [IX_departamentos_nombre_ci]
                    ON [docflow].[departamentos]([nombre_normalizado]);
                    """);

                migrationBuilder.Sql("""
                    CREATE UNIQUE INDEX [IX_departamentos_nivcod_ci]
                    ON [docflow].[departamentos]([nivcod_normalizado]);
                    """);
            }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            if (ActiveProvider.Contains("Npgsql", StringComparison.OrdinalIgnoreCase))
            {
                migrationBuilder.Sql("DROP INDEX IF EXISTS docflow.\"IX_departamentos_nombre_ci\";");
                migrationBuilder.Sql("DROP INDEX IF EXISTS docflow.\"IX_departamentos_nivcod_ci\";");
                migrationBuilder.Sql("ALTER TABLE docflow.departamentos DROP COLUMN IF EXISTS nombre_normalizado;");
                migrationBuilder.Sql("ALTER TABLE docflow.departamentos DROP COLUMN IF EXISTS nivcod_normalizado;");
            }
            else if (ActiveProvider.Contains("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                migrationBuilder.Sql("DROP INDEX [IX_departamentos_nombre_ci] ON [docflow].[departamentos];");
                migrationBuilder.Sql("DROP INDEX [IX_departamentos_nivcod_ci] ON [docflow].[departamentos];");
                migrationBuilder.Sql("ALTER TABLE [docflow].[departamentos] DROP COLUMN [nombre_normalizado], [nivcod_normalizado];");
            }

            migrationBuilder.RenameColumn(
                name: "nivcod",
                schema: "docflow",
                table: "departamentos",
                newName: "codigo");

            migrationBuilder.RenameColumn(
                name: "id_departamento",
                schema: "docflow",
                table: "departamentos",
                newName: "id");

            migrationBuilder.CreateIndex(
                name: "IX_departamentos_codigo",
                schema: "docflow",
                table: "departamentos",
                column: "codigo",
                unique: true);
        }
    }
}
