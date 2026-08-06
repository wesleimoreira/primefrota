using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixUniqueIndexesPerTenant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Veiculos_Placa",
                table: "Veiculos");

            migrationBuilder.DropIndex(
                name: "IX_Motoristas_CNH",
                table: "Motoristas");

            migrationBuilder.DropIndex(
                name: "IX_Motoristas_Email",
                table: "Motoristas");

            migrationBuilder.CreateIndex(
                name: "IX_Veiculos_EmpresaId_Placa",
                table: "Veiculos",
                columns: new[] { "EmpresaId", "Placa" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motoristas_EmpresaId_CNH",
                table: "Motoristas",
                columns: new[] { "EmpresaId", "CNH" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motoristas_EmpresaId_Email",
                table: "Motoristas",
                columns: new[] { "EmpresaId", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Veiculos_EmpresaId_Placa",
                table: "Veiculos");

            migrationBuilder.DropIndex(
                name: "IX_Motoristas_EmpresaId_CNH",
                table: "Motoristas");

            migrationBuilder.DropIndex(
                name: "IX_Motoristas_EmpresaId_Email",
                table: "Motoristas");

            migrationBuilder.CreateIndex(
                name: "IX_Veiculos_Placa",
                table: "Veiculos",
                column: "Placa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motoristas_CNH",
                table: "Motoristas",
                column: "CNH",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motoristas_Email",
                table: "Motoristas",
                column: "Email",
                unique: true);
        }
    }
}
