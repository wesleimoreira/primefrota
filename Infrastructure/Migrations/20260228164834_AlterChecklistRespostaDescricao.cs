using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlterChecklistRespostaDescricao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Item",
                table: "ChecklistRespostas");

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "ChecklistRespostas",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "ChecklistRespostas");

            migrationBuilder.AddColumn<int>(
                name: "Item",
                table: "ChecklistRespostas",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
