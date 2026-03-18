using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GenericCollectionNew
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 2: Nhap danh sach va tinh tong");
            Console.WriteLine("======================================");

            List<int> danhSachSo = new List<int>();

            Console.Write("Ban muon nhap bao nhieu so: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap so thu " + (i + 1) + ": ");
                int giaTri = int.Parse(Console.ReadLine());
                danhSachSo.Add(giaTri);
            }
            int tong = danhSachSo.Sum();

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Tong cac phan tu trong danh sach la: " + tong);

            Console.ReadLine();
        }
    }
}