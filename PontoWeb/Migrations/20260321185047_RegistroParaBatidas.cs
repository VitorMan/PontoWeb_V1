using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class RegistroParaBatidas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CartaoPonto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FuncionarioId = table.Column<int>(type: "int", nullable: false),
                    Dia = table.Column<DateOnly>(type: "date", nullable: false),
                    Entrada1 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Entrada2 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Entrada3 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Entrada4 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Entrada5 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Saida1 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Saida2 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Saida3 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Saida4 = table.Column<TimeOnly>(type: "time", nullable: false),
                    Saida5 = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartaoPonto", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartaoPonto");
        }
    }
}
