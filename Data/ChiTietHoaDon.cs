using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class ChiTietHoaDon
    {
        public long ID { get; set; }
        public long HoaDonID { get; set; }
        public long XeID { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
}
