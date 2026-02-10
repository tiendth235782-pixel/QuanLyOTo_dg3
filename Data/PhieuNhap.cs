using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class PhieuNhap
    {
        public long ID { get; set; }
        public DateTime NgayNhap { get; set; }
        public int NhanVienID { get; set; }
        public string? GhiChu { get; set; }
    }
}
