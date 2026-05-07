using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class Importacao : Migration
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

            migrationBuilder.RenameColumn(
                name: "Dia",
                table: "CartaoPonto",
                newName: "Data");

            migrationBuilder.AddColumn<string>(
                name: "FuncionarioDocumento",
                table: "Registros",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FuncionariosId",
                table: "CartaoPonto",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartaoPonto_FuncionariosId",
                table: "CartaoPonto",
                column: "FuncionariosId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionariosId",
                table: "CartaoPonto",
                column: "FuncionariosId",
                principalTable: "Funcionarios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionariosId",
                table: "CartaoPonto");

            migrationBuilder.DropIndex(
                name: "IX_CartaoPonto_FuncionariosId",
                table: "CartaoPonto");

            migrationBuilder.DropColumn(
                name: "FuncionarioDocumento",
                table: "Registros");

            migrationBuilder.DropColumn(
                name: "FuncionariosId",
                table: "CartaoPonto");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "CartaoPonto",
                newName: "Dia");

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
