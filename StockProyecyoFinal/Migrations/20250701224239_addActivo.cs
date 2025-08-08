using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockProyecyoFinal.Migrations
{
    /// <inheritdoc />
    public partial class addActivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EstaActivo",
                table: "Productos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstaActiva",
                table: "Categorias",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstaActivo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "EstaActiva",
                table: "Categorias");
        }
    }
}
