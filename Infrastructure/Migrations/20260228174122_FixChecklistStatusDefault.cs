using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixChecklistStatusDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Corrige registros com Status=0 (valor inválido gerado pelo Npgsql ao aplicar AddChecklistStatus)
            migrationBuilder.Sql("UPDATE \"Checklists\" SET \"Status\" = 1 WHERE \"Status\" = 0;");
            migrationBuilder.Sql("ALTER TABLE \"Checklists\" ALTER COLUMN \"Status\" SET DEFAULT 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Checklists\" ALTER COLUMN \"Status\" SET DEFAULT 0;");
        }
    }
}
