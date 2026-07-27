using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditIpUserAgent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "direccion_ip",
                schema: "docflow",
                table: "registros_auditoria",
                type: "character varying(45)",
                maxLength: 45,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "user_agent",
                schema: "docflow",
                table: "registros_auditoria",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                schema: "docflow",
                table: "plantillas_numeracion",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "direccion_ip",
                schema: "docflow",
                table: "registros_auditoria");

            migrationBuilder.DropColumn(
                name: "user_agent",
                schema: "docflow",
                table: "registros_auditoria");

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                schema: "docflow",
                table: "plantillas_numeracion",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldDefaultValue: "");
        }
    }
}
