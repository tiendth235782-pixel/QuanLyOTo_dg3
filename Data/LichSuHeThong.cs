using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class LichSuHeThong
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public string? HanhDong { get; set; }
        public string? BangDuLieu { get; set; }
        public DateTime ThoiGian { get; set; }
        public string? MoTa { get; set; }
    }
}
