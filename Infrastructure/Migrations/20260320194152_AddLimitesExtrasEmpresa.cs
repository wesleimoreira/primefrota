using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLimitesExtrasEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""Empresas"" ADD COLUMN IF NOT EXISTS ""LimiteVeiculosExtra"" integer NOT NULL DEFAULT 0;");
            migrationBuilder.Sql(@"ALTER TABLE ""Empresas"" ADD COLUMN IF NOT EXISTS ""LimiteUsuariosExtra"" integer NOT NULL DEFAULT 0;");
            migrationBuilder.Sql(@"ALTER TABLE ""Empresas"" ADD COLUMN IF NOT EXISTS ""LimiteMotoristasExtra"" integer NOT NULL DEFAULT 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "LimiteVeiculosExtra",   table: "Empresas");
            migrationBuilder.DropColumn(name: "LimiteUsuariosExtra",   table: "Empresas");
            migrationBuilder.DropColumn(name: "LimiteMotoristasExtra", table: "Empresas");
        }
    }
}
