using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai9ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 9: Loai bo phan tu trung lap");
            Console.WriteLine("======================================");
            List<int> numbers = new List<int>();
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap so thu " + (i + 1) + ": ");
                int value = int.Parse(Console.ReadLine());
                numbers.Add(value);
            }
            List<int> distinctList = numbers.Distinct().ToList();

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Danh sach sau khi loai bo phan tu trung la:");
            foreach (int num in distinctList)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            Console.ReadLine();
        }
    }
}