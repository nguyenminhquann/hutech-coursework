using System;
using System.Collections.Generic;
using System.Linq;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class StudentDAL
    {
        public List<Student> LayDanhSach()
        {
            using var db = new AppDbContext();
            return db.Students.OrderBy(sv => sv.Id).ToList();
        }

        public Student? LayTheoId(int id)
        {
            using var db = new AppDbContext();
            return db.Students.FirstOrDefault(sv => sv.Id == id);
        }

        public void ThemMoi(Student sv)
        {
            using var db = new AppDbContext();
            db.Students.Add(sv);
            db.SaveChanges();
        }

        public void CapNhat(Student sv)
        {
            using var db = new AppDbContext();

            Student? svTrongDb = db.Students.FirstOrDefault(x => x.Id == sv.Id);
            if (svTrongDb == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần cập nhật trong cơ sở dữ liệu!");
            }

            svTrongDb.FullName = sv.FullName;
            svTrongDb.Grade = sv.Grade;

            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new AppDbContext();
            Student? svTrongDb = db.Students.FirstOrDefault(x => x.Id == id);
            if (svTrongDb == null) return;

            db.Students.Remove(svTrongDb);
            db.SaveChanges();
        }

        public List<Student> LocSinhVienDat()
        {
            using var db = new AppDbContext();
            return db.Students
                .Where(sv => sv.Grade >= 5)
                .OrderByDescending(sv => sv.Grade)
                .ToList();
        }
    }
}