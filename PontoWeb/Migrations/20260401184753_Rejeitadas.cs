using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class Rejeitadas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionariosId",
                table: "CartaoPonto");

            migrationBuilder.DropIndex(
                name: "IX_CartaoPonto_FuncionariosId",
                table: "CartaoPonto");

            migrationBuilder.DropColumn(
                name: "FuncionariosId",
                table: "CartaoPonto");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Registros",
                type: "nvarchar(34)",
                maxLength: 34,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Motivo",
                table: "Registros",
                type: "nvarchar(max)",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartaoPonto_Funcionarios_FuncionarioId",
                table: "CartaoPonto");

            migrationBuilder.DropIndex(
                name: "IX_CartaoPonto_FuncionarioId",
                table: "CartaoPonto");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Registros");

            migrationBuilder.DropColumn(
                name: "Motivo",
                table: "Registros");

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
    }
}
