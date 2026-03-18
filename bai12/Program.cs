using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai12ge
{
    class Student
    {
        public int Id;
        public string Name;

        public Student(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 12: Tim sinh vien theo ten trong List");
            Console.WriteLine("======================================");
            List<Student> dsSinhVien = new List<Student> {
                new Student(1, "An"),
                new Student(2, "Binh"),
                new Student(3, "Chi"),
                new Student(4, "Dung")
            };
            Console.WriteLine("Danh sach hien tai: An, Binh, Chi, Dung");
            Console.Write("Nhap ten sinh vien can tim: ");
            string tenTimKiem = Console.ReadLine();
            var ketQua = dsSinhVien.FirstOrDefault(s => s.Name.Equals(tenTimKiem, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("--------------------------------------");
            if (ketQua != null)
            {
                Console.WriteLine("Da tim thay sinh vien!");
                Console.WriteLine("ID: " + ketQua.Id + " | Ten: " + ketQua.Name);
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien co ten: " + tenTimKiem);
            }
            Console.ReadLine();
        }
    }
}