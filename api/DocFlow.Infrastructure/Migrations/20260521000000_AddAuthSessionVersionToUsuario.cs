using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    [DbContext(typeof(DocFlowDbContext))]
    [Migration("20260521000000_AddAuthSessionVersionToUsuario")]
    public partial class AddAuthSessionVersionToUsuario : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "auth_session_version",
                schema: "docflow",
                table: "usuarios",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "auth_session_version",
                schema: "docflow",
                table: "usuarios");
        }
    }
}
