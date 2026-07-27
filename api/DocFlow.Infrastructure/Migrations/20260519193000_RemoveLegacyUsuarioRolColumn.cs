using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{
    [DbContext(typeof(DocFlowDbContext))]
    [Migration("20260519193000_RemoveLegacyUsuarioRolColumn")]
    public partial class RemoveLegacyUsuarioRolColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (ActiveProvider.Contains("Npgsql"))
            {
                migrationBuilder.Sql(
                    @"
UPDATE docflow.usuarios u
SET rol_id = r.id
FROM docflow.roles r
WHERE u.rol_id IS NULL
  AND u.rol IS NOT NULL
  AND btrim(u.rol) <> ''
  AND lower(u.rol) = lower(r.nombre);

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM docflow.usuarios u
        WHERE u.rol_id IS NULL
          AND u.rol IS NOT NULL
          AND btrim(u.rol) <> ''
    ) THEN
        RAISE EXCEPTION 'Cannot drop docflow.usuarios.rol: unresolved legacy role names still exist without rol_id.';
    END IF;
END $$;");
            }
            else if (ActiveProvider.Contains("SqlServer"))
            {
                migrationBuilder.Sql(
                    @"
UPDATE u
SET u.rol_id = r.id
FROM docflow.usuarios u
INNER JOIN docflow.roles r ON LOWER(u.rol) = LOWER(r.nombre)
WHERE u.rol_id IS NULL
  AND u.rol IS NOT NULL
  AND LTRIM(RTRIM(u.rol)) <> '';

IF EXISTS (
    SELECT 1
    FROM docflow.usuarios u
    WHERE u.rol_id IS NULL
      AND u.rol IS NOT NULL
      AND LTRIM(RTRIM(u.rol)) <> ''
)
    THROW 50000, 'Cannot drop docflow.usuarios.rol: unresolved legacy role names still exist without rol_id.', 1;");
            }

            migrationBuilder.DropColumn(
                name: "rol",
                schema: "docflow",
                table: "usuarios");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "rol",
                schema: "docflow",
                table: "usuarios",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Usuario");
        }
    }
}
