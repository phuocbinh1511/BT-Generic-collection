using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai6ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 6: Kiem tra su ton tai cua phan tu");
            Console.WriteLine("======================================");
            List<string> dsTraiCay = new List<string> { "Tao", "Chuoi", "Cam", "Xoai" };

            Console.WriteLine("Danh sach hien co: Tao, Chuoi, Cam, Xoai");

            Console.Write("Nhap ten trai cay ban muon tim: ");
            string timKiem = Console.ReadLine();

            // Su dung phuong thuc Contains
            bool isExist = dsTraiCay.Contains(timKiem);

            Console.WriteLine("--------------------------------------");
            if (isExist)
            {
                Console.WriteLine("Ket qua: '" + timKiem + "' CO ton tai trong danh sach.");
            }
            else
            {
                Console.WriteLine("Ket qua: '" + timKiem + "' KHONG ton tai trong danh sach.");
            }

            Console.ReadLine();
        }
    }
}