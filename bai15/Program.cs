using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai15ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 15: Su dung Dictionary lam tu dien Anh - Viet");
            Console.WriteLine("======================================");
            Dictionary<string, string> tuDien = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            tuDien.Add("Hello", "Xin chao");
            tuDien.Add("Student", "Sinh vien");
            tuDien.Add("Computer", "May tinh");
            tuDien.Add("Program", "Chuong trinh");
            tuDien.Add("School", "Truong hoc");

            Console.WriteLine("Tu dien hien co cac tu: Hello, Student, Computer, Program, School");

            // 3. Nhap tu tieng Anh va tra nghia
            Console.Write("\nNhap tu tieng Anh can tra nghia: ");
            string tuCanTra = Console.ReadLine();

            Console.WriteLine("--------------------------------------");
            if (tuDien.TryGetValue(tuCanTra, out string nghiaTiengViet))
            {
                Console.WriteLine("Nghia cua tu '" + tuCanTra + "' la: " + nghiaTiengViet);
            }
            else
            {
                Console.WriteLine("Rat tiec, tu '" + tuCanTra + "' chua co trong tu dien.");
            }

            Console.ReadLine();
        }
    }
}