using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockProyecyoFinal.Migrations
{
    /// <inheritdoc />
    public partial class activaVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EstaActiva",
                table: "Ventas",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstaActiva",
                table: "Ventas");
        }
    }
}
