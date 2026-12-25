using System.ComponentModel;

namespace QuanLyNhanVien
{
    public class NhanVien
    {
        [DisplayName("MSNV")]
        public string MSNV { get; set; } = "";

        [DisplayName("Tên NV")]
        public string TenNV { get; set; } = "";

        [DisplayName("Lương CB")]
        public double LuongCB { get; set; }

        public NhanVien() { }

        public NhanVien(string msnv, string tenNV, double luongCB)
        {
            MSNV = msnv;
            TenNV = tenNV;
            LuongCB = luongCB;
        }
    }
}