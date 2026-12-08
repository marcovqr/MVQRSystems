using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVQRSystems.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConfiguracionRegional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConfiguracionesRegionales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CodigoPais = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Moneda = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CodigoMoneda = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    SimboloMoneda = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Idioma = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FormatoFecha = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ZonaHoraria = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CodigoTelefonico = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Notas = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesRegionales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfiguracionesRegionales_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesRegionales_EmpresaId",
                table: "ConfiguracionesRegionales",
                column: "EmpresaId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionesRegionales");
        }
    }
}
