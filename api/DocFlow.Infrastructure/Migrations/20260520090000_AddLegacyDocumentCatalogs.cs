using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocFlow.Infrastructure.Data.Migrations
{

    [DbContext(typeof(DocFlowDbContext))]
    [Migration("20260520090000_AddLegacyDocumentCatalogs")]
    public partial class AddLegacyDocumentCatalogs : Migration
    {
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "docflow");

        migrationBuilder.CreateTable(
            name: "SECATALO",
            schema: "docflow",
            columns: table => new
            {
                CATCOD = table.Column<int>(type: "integer", nullable: false),
                CATDESC = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SECATALO", x => x.CATCOD);
            });

        migrationBuilder.CreateTable(
            name: "SECLASEG",
            schema: "docflow",
            columns: table => new
            {
                DFClasif = table.Column<short>(type: "smallint", nullable: false),
                DFNCLASIF = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                DFDClasif = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SECLASEG", x => x.DFClasif);
            });

        migrationBuilder.CreateTable(
            name: "SECORFOR",
            schema: "docflow",
            columns: table => new
            {
                CORRTIP = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                CORRNRO = table.Column<int>(type: "integer", nullable: false),
                CORRDES = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                CORRFCH = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SECORFOR", x => x.CORRTIP);
            });

        migrationBuilder.CreateTable(
            name: "SEFORDOC",
            schema: "docflow",
            columns: table => new
            {
                tipo_cod = table.Column<short>(type: "smallint", nullable: false),
                TIPO_REC = table.Column<short>(type: "smallint", nullable: false),
                TIPO_INT = table.Column<short>(type: "smallint", nullable: false),
                tipo_desc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CORRN = table.Column<int>(type: "integer", nullable: false),
                CORRFECHA = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                TIPO_ENV = table.Column<int>(type: "integer", nullable: true),
                SEFORDOCVISTAI = table.Column<short>(type: "smallint", nullable: false),
                SEFORDOCVISTAE = table.Column<short>(type: "smallint", nullable: false),
                SEFORDOCVISTAR = table.Column<short>(type: "smallint", nullable: false),
                SEFORDOCFORMATONUM = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SEFORDOC", x => x.tipo_cod);
            });

        migrationBuilder.CreateTable(
            name: "SEFORPLA",
            schema: "docflow",
            columns: table => new
            {
                codform = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                USUCOD = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                tipo_cod = table.Column<short>(type: "smallint", nullable: true),
                nomform = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                blobform = table.Column<byte[]>(type: "bytea", nullable: false),
                sisform = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                obsform = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                extform = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                alto = table.Column<double>(type: "double precision", nullable: true),
                ancho = table.Column<double>(type: "double precision", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SEFORPLA", x => x.codform);
            });

        migrationBuilder.CreateTable(
            name: "SeFormaEnvio",
            schema: "docflow",
            columns: table => new
            {
                IdFormaEnvio = table.Column<short>(type: "smallint", nullable: false),
                FormaEnvio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeFormaEnvio", x => x.IdFormaEnvio);
            });

        migrationBuilder.CreateTable(
            name: "SEREMTIP",
            schema: "docflow",
            columns: table => new
            {
                REMTIPO = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                REMDESC = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SEREMTIP", x => x.REMTIPO);
            });

        migrationBuilder.CreateTable(
            name: "SETIPTAR",
            schema: "docflow",
            columns: table => new
            {
                DFTACCION = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                DFTACOBSV = table.Column<string>(type: "text", nullable: true),
                DFTACDESC = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SETIPTAR", x => x.DFTACCION);
            });

        migrationBuilder.CreateTable(
            name: "SEREM",
            schema: "docflow",
            columns: table => new
            {
                REMCod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                REMRUTVALID = table.Column<short>(type: "smallint", nullable: true),
                REMSECTOR = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                REMNomb = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                REMECOMUNA = table.Column<string>(type: "character varying(18)", maxLength: 18, nullable: true),
                REMNRO = table.Column<int>(type: "integer", nullable: true),
                REMEMAIL = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                REMFAX = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                REMRUT = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                REMDIREC = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                REMTELEF = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                REMTIPO = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                REMZIP = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                REMREGION = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                REMBLOCK = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                REMCALLE = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                REMCODDOCDIGITAL = table.Column<decimal>(type: "numeric", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SEREM", x => x.REMCod);
                table.ForeignKey(
                    name: "FK_SEREM_SEREMTIP_REMTIPO",
                    column: x => x.REMTIPO,
                    principalSchema: "docflow",
                    principalTable: "SEREMTIP",
                    principalColumn: "REMTIPO",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SESUBCATEGORIAS",
            schema: "docflow",
            columns: table => new
            {
                CATCOD = table.Column<int>(type: "integer", nullable: false),
                IDSUBCATEGORIA = table.Column<short>(type: "smallint", nullable: false),
                SUBCATENOMBRE = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                SUBCATEDESCRIPCION = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SESUBCATEGORIAS", x => new { x.CATCOD, x.IDSUBCATEGORIA });
                table.ForeignKey(
                    name: "FK_SESUBCATEGORIAS_SECATALO_CATCOD",
                    column: x => x.CATCOD,
                    principalSchema: "docflow",
                    principalTable: "SECATALO",
                    principalColumn: "CATCOD",
                    onDelete: ReferentialAction.Restrict);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "SESUBCATEGORIAS", schema: "docflow");
        migrationBuilder.DropTable(name: "SEREM", schema: "docflow");
        migrationBuilder.DropTable(name: "SETIPTAR", schema: "docflow");
        migrationBuilder.DropTable(name: "SEREMTIP", schema: "docflow");
        migrationBuilder.DropTable(name: "SeFormaEnvio", schema: "docflow");
        migrationBuilder.DropTable(name: "SEFORDOC", schema: "docflow");
        migrationBuilder.DropTable(name: "SEFORPLA", schema: "docflow");
        migrationBuilder.DropTable(name: "SECORFOR", schema: "docflow");
        migrationBuilder.DropTable(name: "SECLASEG", schema: "docflow");
        migrationBuilder.DropTable(name: "SECATALO", schema: "docflow");
    }
    }
}
