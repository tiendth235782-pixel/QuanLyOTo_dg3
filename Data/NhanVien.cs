using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class NhanVien
    {
        public int ID { get; set; }
        public string? Ho { get; set; }
        public string? Ten { get; set; }
        public string? GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }
        public string? DiaChi { get; set; }
        public string? DienThoai { get; set; }
        public int PhongBanID { get; set; }
        public string? Anh { get; set; }
    }
}
