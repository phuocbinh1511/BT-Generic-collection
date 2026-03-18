using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai16ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 16: Dem so lan xuat hien cua ky tu");
            Console.WriteLine("======================================");
            Console.Write("Nhap vao mot chuoi bat ky: ");
            string input = Console.ReadLine();
            Dictionary<char, int> charCounts = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (c == ' ') continue;

                if (charCounts.ContainsKey(c))
                {
                    charCounts[c]++;
                }
                else
                {
                    charCounts[c] = 1;
                }
            }
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Ket qua thong ke:");
            foreach (var pair in charCounts)
            {
                Console.WriteLine("Ky tu '" + pair.Key + "' xuat hien: " + pair.Value + " lan");
            }

            Console.ReadLine();
        }
    }
}