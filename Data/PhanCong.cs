using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class PhanCong
    {
        public int ID { get; set; }
        public long HoaDonID { get; set; }
        public long NhanVienID { get; set; }
        public DateTime NgayPhanCong { get; set; }
        public string? TrangThai { get; set; }
    }
}
