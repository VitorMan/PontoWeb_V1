using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class ItensDeCalculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AlmocoLiovre",
                table: "Horarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Compensado",
                table: "Horarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Folga",
                table: "Horarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Neutro",
                table: "Horarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AlmocoLiovre",
                table: "CartaoPonto",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Compensado",
                table: "CartaoPonto",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Folga",
                table: "CartaoPonto",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Neutro",
                table: "CartaoPonto",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlmocoLiovre",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "Compensado",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "Folga",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "Neutro",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "AlmocoLiovre",
                table: "CartaoPonto");

            migrationBuilder.DropColumn(
                name: "Compensado",
                table: "CartaoPonto");

            migrationBuilder.DropColumn(
                name: "Folga",
                table: "CartaoPonto");

            migrationBuilder.DropColumn(
                name: "Neutro",
                table: "CartaoPonto");
        }
    }
}
