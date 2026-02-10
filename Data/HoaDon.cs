using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class HoaDon
    {
        public int ID { get; set; }
        public int KhachHangID { get; set; }
        public int NhanVienID { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public string? TrangThai { get; set; }
    }
}
