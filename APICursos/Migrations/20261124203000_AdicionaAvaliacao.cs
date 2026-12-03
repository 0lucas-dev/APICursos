using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICursos.Migrations
{
    public partial class AdicionaAvaliacao : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Avaliacao",
                table: "Cursos",
                type: "REAL",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avaliacao",
                table: "Cursos");
        }
    }
}
