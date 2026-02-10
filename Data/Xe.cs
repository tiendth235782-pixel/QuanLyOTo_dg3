using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyOTo.Data
{
    internal class Xe
    {
        public int XeID { get; set; }
        public string? TenXe { get; set; }
        public int HangXeID { get; set; }
        public int DongXeID { get; set; }
        public int NamSanXuat { get; set; }
        public string? MauSac { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public string? TinhTrang { get; set; }
        public string? MoTa { get; set; }
    }
}
