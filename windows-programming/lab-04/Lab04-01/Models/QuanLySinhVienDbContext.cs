using Microsoft.EntityFrameworkCore;

namespace Lab04_01.Models
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<SinhVien> SinhViens { get; set; } = null!;
        public DbSet<Khoa> Khoas { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;Database=Lab04_01_QuanLySV;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}