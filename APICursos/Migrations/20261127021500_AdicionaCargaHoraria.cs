using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICursos.Migrations
{
    public partial class AdicionaCargaHoraria : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CargaHoraria",
                table: "Cursos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargaHoraria",
                table: "Cursos");
        }
    }
}
