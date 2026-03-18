using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai17ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 17: Tim so xuat hien nhieu nhat");
            Console.WriteLine("======================================");
            List<int> numbers = new List<int>();
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap so thu " + (i + 1) + ": ");
                numbers.Add(int.Parse(Console.ReadLine()));
            }
            Dictionary<int, int> counts = new Dictionary<int, int>();
            foreach (int x in numbers)
            {
                if (counts.ContainsKey(x)) counts[x]++;
                else counts[x] = 1;
            }
            var mostFrequent = counts.OrderByDescending(x => x.Value).FirstOrDefault();

            Console.WriteLine("--------------------------------------");
            if (numbers.Count > 0)
            {
                Console.WriteLine("So xuat hien nhieu nhat la: " + mostFrequent.Key);
                Console.WriteLine("So lan xuat hien: " + mostFrequent.Value + " lan");
            }
            else
            {
                Console.WriteLine("Danh sach trong!");
            }

            Console.ReadLine();
        }
    }
}