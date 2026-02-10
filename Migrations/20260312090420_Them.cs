using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyOTo.Migrations
{
    /// <inheritdoc />
    public partial class Them : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MaPhongBan",
                table: "NhanVien",
                newName: "PhongBanID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PhongBanID",
                table: "NhanVien",
                newName: "MaPhongBan");
        }
    }
}
