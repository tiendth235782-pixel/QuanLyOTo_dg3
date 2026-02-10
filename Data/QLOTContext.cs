using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class QLOTContext : DbContext
    {
        public DbSet<PhanQuyen> PhanQuyen { get; set; }
        public DbSet<PhongBan> PhongBan { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<HangXe> HangXe { get; set; }
        public DbSet<DongXe> DongXe { get; set; }
        public DbSet<Xe> Xe { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public DbSet<ThanhToan> ThanhToan { get; set; }
        public DbSet<CongNo> CongNo { get; set; }
        public DbSet<ThanhToanCongNo> ThanhToanCongNo { get; set; }
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhap { get; set; }
        public DbSet<PhanCong> PhanCong { get; set; }
        public DbSet<LichSuHeThong> LichSuHeThong { get; set; }
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<ChiTietDichVu> ChiTietDichVu { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLOTConnection"].ConnectionString);
        }
    }
}
