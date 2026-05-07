using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddCalculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calculos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FuncionarioId = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Extras = table.Column<TimeSpan>(type: "time(0)", nullable: false),
                    Faltas = table.Column<TimeSpan>(type: "time(0)", nullable: false),
                    Normais = table.Column<TimeSpan>(type: "time(0)", nullable: false),
                    Carga = table.Column<TimeSpan>(type: "time(0)", nullable: false),
                    Noturno = table.Column<TimeSpan>(type: "time(0)", nullable: false),
                    Ajuste = table.Column<TimeSpan>(type: "time(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calculos", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calculos");
        }
    }
}
