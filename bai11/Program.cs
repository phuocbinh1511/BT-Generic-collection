using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai11ge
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
            Console.WriteLine("Bai 11: Luu danh sach sinh vien (Object List)");
            Console.WriteLine("======================================");
            List<Student> dsSinhVien = new List<Student>();
            dsSinhVien.Add(new Student(1, "An"));
            dsSinhVien.Add(new Student(2, "Binh"));
            dsSinhVien.Add(new Student(3, "Chi"));
            Console.WriteLine("Thong tin danh sach sinh vien:");
            foreach (var sv in dsSinhVien)
            {
                Console.WriteLine("ID: " + sv.Id + " | Ten: " + sv.Name);
            }

            Console.ReadLine();
        }
    }
}