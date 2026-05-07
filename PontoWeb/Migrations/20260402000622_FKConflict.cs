using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class FKConflict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Funcionarios_FuncionarioId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_FuncionarioId",
                table: "Registros");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Registros_FuncionarioId",
                table: "Registros",
                column: "FuncionarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Funcionarios_FuncionarioId",
                table: "Registros",
                column: "FuncionarioId",
                principalTable: "Funcionarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
