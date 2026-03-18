using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai10ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 10: Tim gia tri nho nhat trong danh sach");
            Console.WriteLine("======================================");

            List<int> numbers = new List<int> { 45, 12, 8, 99, 5, 24 };

            Console.WriteLine("Danh sach cac so: 45, 12, 8, 99, 5, 24");

            if (numbers.Count > 0)
            {
                int soNhoNhat = numbers.Min();
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Gia tri nho nhat trong danh sach la: " + soNhoNhat);
            }
            else
            {
                Console.WriteLine("Danh sach dang trong!");
            }

            Console.ReadLine();
        }
    }
}