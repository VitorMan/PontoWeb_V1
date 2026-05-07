using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class RegistroParaBatidas2Inverse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batidas_Funcionarios_FuncionarioId",
                table: "Batidas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Batidas",
                table: "Batidas");

            migrationBuilder.RenameTable(
                name: "Batidas",
                newName: "Registros");

            migrationBuilder.RenameIndex(
                name: "IX_Batidas_FuncionarioId",
                table: "Registros",
                newName: "IX_Registros_FuncionarioId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Registros",
                table: "Registros",
                column: "Id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Funcionarios_FuncionarioId",
                table: "Registros",
                column: "FuncionarioId",
                principalTable: "Funcionarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionarioId",
                table: "CartaoPonto");

            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Funcionarios_FuncionarioId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_CartaoPonto_FuncionarioId",
                table: "CartaoPonto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Registros",
                table: "Registros");

            migrationBuilder.RenameTable(
                name: "Registros",
                newName: "Batidas");

            migrationBuilder.RenameIndex(
                name: "IX_Registros_FuncionarioId",
                table: "Batidas",
                newName: "IX_Batidas_FuncionarioId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Batidas",
                table: "Batidas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Batidas_Funcionarios_FuncionarioId",
                table: "Batidas",
                column: "FuncionarioId",
                principalTable: "Funcionarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
