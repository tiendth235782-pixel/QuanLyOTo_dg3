using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class ThanhToan
    {
        public long ID { get; set; }
        public int HoaDonID { get; set; }
        public int KhachHangID { get; set; }
        public decimal SoTienThanhToan { get; set; }
        public DateTime NgayThanhToan { get; set; }
        public string? PhuongThuc { get; set; }
    }
}
