using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class DongXe
    {
        public int ID { get; set; }
        public string? TenDongXe { get; set; }
        public int HangXeID { get; set; }
        public string? MoTa { get; set; }
    }

    public class DanhSachDongXe
    {
        public int ID { get; set; }
        public int HangXeID { get; set; }
        public string TenHangXe { get; set; }
        public string TenDongXe { get; set; }
        public string MoTa { get; set; }
    }
}
