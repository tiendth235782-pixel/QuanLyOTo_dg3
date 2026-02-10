using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class CongNo
    {
        public long ID { get; set; }
        public long HoaDonID { get; set; }
        public long KhachHangID { get; set; }
        public decimal SoTienNo { get; set; }
        public decimal SoTienDaTra { get; set; }
        public DateTime NgayNo { get; set; }
        public DateTime HanThanhToan { get; set; }
        public string? TrangThai { get; set; }
    }
}
