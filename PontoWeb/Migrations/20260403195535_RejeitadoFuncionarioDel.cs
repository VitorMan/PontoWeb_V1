using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class RejeitadoFuncionarioDel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rejeitados_Funcionarios_FuncionarioId",
                table: "Rejeitados");

            migrationBuilder.DropIndex(
                name: "IX_Rejeitados_FuncionarioId",
                table: "Rejeitados");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Rejeitados_FuncionarioId",
                table: "Rejeitados",
                column: "FuncionarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rejeitados_Funcionarios_FuncionarioId",
                table: "Rejeitados",
                column: "FuncionarioId",
                principalTable: "Funcionarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
