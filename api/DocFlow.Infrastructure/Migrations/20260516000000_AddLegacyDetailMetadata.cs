using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Migrations
{
    public partial class AddLegacyDetailMetadata : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_ingreso",
                schema: "docflow",
                table: "documentos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_recepcion",
                schema: "docflow",
                table: "documentos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_envio",
                schema: "docflow",
                table: "documentos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_expiracion",
                schema: "docflow",
                table: "documentos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tema",
                schema: "docflow",
                table: "documentos",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "categoria",
                schema: "docflow",
                table: "documentos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sub_categoria",
                schema: "docflow",
                table: "documentos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "clasificacion",
                schema: "docflow",
                table: "documentos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "forma_envio",
                schema: "docflow",
                table: "documentos",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "departamento_originador_id",
                schema: "docflow",
                table: "documentos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "responsable_id",
                schema: "docflow",
                table: "documentos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rut",
                schema: "docflow",
                table: "usuarios",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_documentos_departamento_originador_id",
                schema: "docflow",
                table: "documentos",
                column: "departamento_originador_id");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_responsable_id",
                schema: "docflow",
                table: "documentos",
                column: "responsable_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_rut",
                schema: "docflow",
                table: "usuarios",
                column: "rut");

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_departamentos_departamento_originador_id",
                schema: "docflow",
                table: "documentos",
                column: "departamento_originador_id",
                principalSchema: "docflow",
                principalTable: "departamentos",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_documentos_usuarios_responsable_id",
                schema: "docflow",
                table: "documentos",
                column: "responsable_id",
                principalSchema: "docflow",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_documentos_departamentos_departamento_originador_id",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropForeignKey(
                name: "FK_documentos_usuarios_responsable_id",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropIndex(
                name: "IX_documentos_departamento_originador_id",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropIndex(
                name: "IX_documentos_responsable_id",
                schema: "docflow",
                table: "documentos");

            migrationBuilder.DropIndex(
                name: "IX_usuarios_rut",
                schema: "docflow",
                table: "usuarios");

            migrationBuilder.DropColumn(name: "fecha_ingreso", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "fecha_recepcion", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "fecha_envio", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "fecha_expiracion", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "tema", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "categoria", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "sub_categoria", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "clasificacion", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "forma_envio", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "departamento_originador_id", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "responsable_id", schema: "docflow", table: "documentos");
            migrationBuilder.DropColumn(name: "rut", schema: "docflow", table: "usuarios");
        }
    }
}
