using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BaiTapTuan2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> students = new List<Student>
            {
                new Student(1, "An", 16),
                new Student(2, "Bình", 14),
                new Student(3, "Anh", 18),
                new Student(4, "Cường", 19),
                new Student(5, "Dũng", 15),
                new Student(6, "Hà", 17)
            };

            // a. In danh sách toàn bộ học sinh
            Console.WriteLine("a. Toàn bộ danh sách học sinh:");
            foreach (var s in students)
            {
                s.Show();
            }

            // b. Tìm và in ra danh sách các học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nb. Học sinh có tuổi từ 15 đến 18:");
            var age15To18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in age15To18)
            {
                s.Show();
            }

            // c. Tìm và in ra học sinh có tên bắt đầu bằng chữ "A"
            Console.WriteLine("\nc. Học sinh có tên bắt đầu bằng chữ \"A\":");
            var nameStartsWithA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
            foreach (var s in nameStartsWithA)
            {
                s.Show();
            }

            // d. Tính tổng tuổi của tất cả học sinh trong danh sách
            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine($"\nd. Tổng tuổi của tất cả học sinh: {totalAge}");

            // e. Tìm và in ra học sinh có tuổi lớn nhất
            Console.WriteLine("\ne. Học sinh có tuổi lớn nhất:");
            int maxAge = students.Max(s => s.Age);
            var oldestStudents = students.Where(s => s.Age == maxAge);
            foreach (var s in oldestStudents)
            {
                s.Show();
            }

            // f. Sắp xếp danh sách học sinh theo tuổi tăng dần và in ra
            Console.WriteLine("\nf. Danh sách học sinh sắp xếp theo tuổi tăng dần:");
            var sortedStudents = students.OrderBy(s => s.Age);
            foreach (var s in sortedStudents)
            {
                s.Show();
            }

            Console.ReadKey();
        }
    }
}