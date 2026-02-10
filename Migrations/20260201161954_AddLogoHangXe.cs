using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyOTo.Migrations
{
    /// <inheritdoc />
    public partial class AddLogoHangXe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Logo",
                table: "HangXe",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Logo",
                table: "HangXe");
        }
    }
}
