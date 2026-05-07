using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class Rejeitadas3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionarioId",
                table: "CartaoPonto");

            migrationBuilder.DropIndex(
                name: "IX_CartaoPonto_FuncionarioId",
                table: "CartaoPonto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CartaoPonto_FuncionarioId",
                table: "CartaoPonto",
                column: "FuncionarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionarioId",
                table: "CartaoPonto",
                column: "FuncionarioId",
                principalTable: "Funcionarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
