using System.ComponentModel;

namespace Lab04_01.Models
{
    public class SinhVien
    {
        public int Id { get; set; }

        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = "";

        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = "";

        [DisplayName("Điểm TB")]
        public double? DiemTB { get; set; }

        // ===== Khóa ngoại (Foreign Key) trỏ tới Khoa =====
        [Browsable(false)]
        public int KhoaId { get; set; }

        [DisplayName("Tên Khoa")]
        public Khoa? Khoa { get; set; }
    }
}