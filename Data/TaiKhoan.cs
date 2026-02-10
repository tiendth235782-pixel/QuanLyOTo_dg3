using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class TaiKhoan
    {
        public int ID { get; set; }
        public string? TenDangNhap { get; set; }
        public string? MatKhau { get; set; }
        public int NhanVienID { get; set; }
        public int PhanQuyenID { get; set; }
    }
}
