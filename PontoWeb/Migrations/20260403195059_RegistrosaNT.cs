using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoWeb.Migrations
{
    /// <inheritdoc />
    public partial class RegistrosaNT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empresas_Endereco_EnderecoEmpresaId",
                table: "Empresas");

            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Funcionarios_FuncionarioId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_FuncionarioId",
                table: "Registros");

            migrationBuilder.AlterColumn<int>(
                name: "EnderecoEmpresaId",
                table: "Empresas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Empresas_Endereco_EnderecoEmpresaId",
                table: "Empresas",
                column: "EnderecoEmpresaId",
                principalTable: "Endereco",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empresas_Endereco_EnderecoEmpresaId",
                table: "Empresas");

            migrationBuilder.AlterColumn<int>(
                name: "EnderecoEmpresaId",
                table: "Empresas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Registros_FuncionarioId",
                table: "Registros",
                column: "FuncionarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Empresas_Endereco_EnderecoEmpresaId",
                table: "Empresas",
                column: "EnderecoEmpresaId",
                principalTable: "Endereco",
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
    }
}
