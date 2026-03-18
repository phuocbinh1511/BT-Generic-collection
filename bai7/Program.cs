using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai7ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 7: Sap xep danh sach tang dan");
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
            numbers.Sort();

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Danh sach sau khi sap xep tang dan la:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine(); 
            Console.ReadLine();
        }
    }
}