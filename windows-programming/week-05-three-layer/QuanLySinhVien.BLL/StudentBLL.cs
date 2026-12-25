using System;
using System.Collections.Generic;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class StudentBLL
    {
        private readonly StudentDAL studentDAL = new StudentDAL();

        public List<Student> LayDanhSach()
        {
            return studentDAL.LayDanhSach();
        }

        public Student? LayTheoId(int id)
        {
            return studentDAL.LayTheoId(id);
        }

        public List<Student> LocSinhVienDat()
        {
            return studentDAL.LocSinhVienDat();
        }

        private void ValidateDuLieu(string hoTen, string diemText, out double diem)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                throw new Exception("Vui lòng nhập họ tên sinh viên!");
            }

            if (string.IsNullOrWhiteSpace(diemText) || !double.TryParse(diemText.Trim(), out diem))
            {
                throw new Exception("Điểm không hợp lệ! Vui lòng nhập số.");
            }

            if (diem < 0 || diem > 10)
            {
                throw new Exception("Điểm phải nằm trong khoảng từ 0 đến 10!");
            }
        }

        public void ThemMoi(string hoTen, string diemText)
        {
            ValidateDuLieu(hoTen, diemText, out double diem);

            Student sv = new Student
            {
                FullName = hoTen.Trim(),
                Grade = diem
            };

            studentDAL.ThemMoi(sv);
        }

        public void CapNhat(int id, string hoTen, string diemText)
        {
            ValidateDuLieu(hoTen, diemText, out double diem);

            Student sv = new Student
            {
                Id = id,
                FullName = hoTen.Trim(),
                Grade = diem
            };

            studentDAL.CapNhat(sv);
        }

        public void Xoa(int id)
        {
            studentDAL.Xoa(id);
        }
    }
}