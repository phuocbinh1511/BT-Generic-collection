using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai8ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 8: Dao nguoc danh sach so nguyen");
            Console.WriteLine("======================================");

            // 1. Tao List<int> voi cac so ban dau
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            Console.WriteLine("Danh sach ban dau: 1, 2, 3, 4, 5");

            numbers.Reverse();

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Danh sach sau khi dao nguoc la:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
         

            Console.ReadLine();
        }
    }
}