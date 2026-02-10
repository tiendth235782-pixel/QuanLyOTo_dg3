using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class ChiTietDichVu
    {
        public int ID { get; set; }

        public int DichVuID { get; set; }

        public long XeID { get; set; }

        public DateTime NgayThucHien { get; set; }

        public string? GhiChu { get; set; }
    }
}
