using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai3ge
{ 

    class Program
    {
        static void Main(string[] args)
        {
        Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
        Console.WriteLine("Bai 3: Tim so lon nhat trong danh sach");
            Console.WriteLine("======================================");

            List<int> danhSachSo = new List<int>();

            // 1. Nhap danh sach so nguyen
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap phan tu thu " + (i + 1) + ": ");
                int giaTri = int.Parse(Console.ReadLine());
                danhSachSo.Add(giaTri);
            }

            // 2. Tim va in ra so lon nhat
            if (danhSachSo.Count > 0)
            {
                int soLonNhat = danhSachSo.Max();
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("So lon nhat trong danh sach la: " + soLonNhat);
            }
            else
            {
                Console.WriteLine("Danh sach dang trong!");
            }

            Console.ReadLine();
        }
    }
}