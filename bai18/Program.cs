using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai18ge
{
    class Student
    {
        public string Name;
        public double Score;

        public Student(string name, double score)
        {
            this.Name = name;
            this.Score = score;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 18: Tim sinh vien co diem cao nhat");
            Console.WriteLine("======================================");
            List<Student> dsSinhVien = new List<Student> {
                new Student("An", 8.5),
                new Student("Binh", 7.0),
                new Student("Chi", 9.5),
                new Student("Dung", 6.5),
                new Student("Giang", 9.0)
            };

            Console.WriteLine("Danh sach sinh vien va diem: An(8.5), Binh(7.0), Chi(9.5), Dung(6.5), Giang(9.0)");
            var svDiemCaoNhat = dsSinhVien.OrderByDescending(s => s.Score).FirstOrDefault();
            Console.WriteLine("--------------------------------------");
            if (svDiemCaoNhat != null)
            {
                Console.WriteLine("Sinh vien co diem cao nhat la: " + svDiemCaoNhat.Name);
                Console.WriteLine("Diem so: " + svDiemCaoNhat.Score);
            }
            else
            {
                Console.WriteLine("Danh sach sinh vien dang trong!");
            }
            Console.ReadLine();
        }
    }
}