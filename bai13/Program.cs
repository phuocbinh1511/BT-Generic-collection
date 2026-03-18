using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai13ge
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
            Console.WriteLine("Bai 13: Dem tong so sinh vien trong List");
            Console.WriteLine("======================================");
            List<Student> dsSinhVien = new List<Student> {
                new Student(1, "An"),
                new Student(2, "Binh"),
                new Student(3, "Chi"),
                new Student(4, "Dung"),
                new Student(5, "Giang")
            };
            int tongSoSV = dsSinhVien.Count;

            Console.WriteLine("Danh sach dang co cac sinh vien: An, Binh, Chi, Dung, Giang");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Tong so sinh vien co trong danh sach la: " + tongSoSV);
            Console.ReadLine();
        }
    }
}
