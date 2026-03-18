using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai5ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 5: Xoa ten sinh vien khoi danh sach");
            Console.WriteLine("======================================");

            List<string> dsSinhVien = new List<string> { "An", "Binh", "Chi", "Dung", "Giang" };

            Console.WriteLine("Danh sach hien tai: An, Binh, Chi, Dung, Giang");

     
            Console.Write("Nhap ten sinh vien muon xoa: ");
            string tenCanXoa = Console.ReadLine();

            bool ketQua = dsSinhVien.Remove(tenCanXoa);

            Console.WriteLine("--------------------------------------");
            if (ketQua)
            {
                Console.WriteLine("Da xoa thanh cong ten: " + tenCanXoa);
            }
            else
            {
                Console.WriteLine("Khong tim thay ten '" + tenCanXoa + "' trong danh sach.");
            }
            Console.WriteLine("Danh sach con lai: " + string.Join(", ", dsSinhVien));
            Console.ReadLine();
        }
    }
}