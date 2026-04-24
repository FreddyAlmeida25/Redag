using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Redag.Migrations
{
    /// <inheritdoc />
    public partial class AddInnerPageBanners : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerContactanos",
                table: "Inicio",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BannerNosotros",
                table: "Inicio",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BannerNoticias",
                table: "Inicio",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BannerProyectos",
                table: "Inicio",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerContactanos",
                table: "Inicio");

            migrationBuilder.DropColumn(
                name: "BannerNosotros",
                table: "Inicio");

            migrationBuilder.DropColumn(
                name: "BannerNoticias",
                table: "Inicio");

            migrationBuilder.DropColumn(
                name: "BannerProyectos",
                table: "Inicio");
        }
    }
}
