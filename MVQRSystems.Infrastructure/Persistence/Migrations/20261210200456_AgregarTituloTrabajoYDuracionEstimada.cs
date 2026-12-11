using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVQRSystems.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTituloTrabajoYDuracionEstimada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DuracionEstimada",
                table: "Cotizaciones",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TituloTrabajo",
                table: "Cotizaciones",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoDetalle",
                table: "CotizacionDetalles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Servicio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DuracionEstimada",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "TituloTrabajo",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "TipoDetalle",
                table: "CotizacionDetalles");
        }
    }
}
