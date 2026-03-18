using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai14ge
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
            Console.WriteLine("Bai 14: Xoa sinh vien theo ID");
            Console.WriteLine("======================================");

            List<Student> dsSinhVien = new List<Student> {
                new Student(101, "An"),
                new Student(102, "Binh"),
                new Student(103, "Chi"),
                new Student(104, "Dung")
            };
            Console.WriteLine("Danh sach hien tai:");
            foreach (var s in dsSinhVien) Console.WriteLine("ID: " + s.Id + " | Ten: " + s.Name);
            Console.Write("\nNhap ID sinh vien muon xoa: ");
            int idCanXoa = int.Parse(Console.ReadLine());
            int soLuongDaXoa = dsSinhVien.RemoveAll(s => s.Id == idCanXoa);

            Console.WriteLine("--------------------------------------");
            if (soLuongDaXoa > 0)
            {
                Console.WriteLine("Da xoa thanh cong sinh vien co ID: " + idCanXoa);
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien nao co ID: " + idCanXoa);
            }
            Console.WriteLine("\nDanh sach con lai:");
            foreach (var s in dsSinhVien) Console.WriteLine("ID: " + s.Id + " | Ten: " + s.Name);
            Console.ReadLine();
        }
    }
}