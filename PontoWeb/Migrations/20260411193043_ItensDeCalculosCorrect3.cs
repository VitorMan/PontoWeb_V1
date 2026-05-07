using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class ItensDeCalculosCorrect3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToleranciaSaidaMinutos",
                table: "Horarios",
                newName: "ToleranciaFaltaMinutos");

            migrationBuilder.RenameColumn(
                name: "ToleranciaEntradaMinutos",
                table: "Horarios",
                newName: "ToleranciaExtraMinutos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToleranciaFaltaMinutos",
                table: "Horarios",
                newName: "ToleranciaSaidaMinutos");

            migrationBuilder.RenameColumn(
                name: "ToleranciaExtraMinutos",
                table: "Horarios",
                newName: "ToleranciaEntradaMinutos");
        }
    }
}
