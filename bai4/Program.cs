using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai4ge
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 4: Dem so chan trong danh sach");
            Console.WriteLine("======================================");

            // 1. Tao List<int> voi cac so bat ky
            List<int> numbers = new List<int> { 12, 7, 8, 20, 15, 33, 40 };

            int countEven = numbers.Count(n => n % 2 == 0);

            Console.WriteLine("Danh sach cac so: 12, 7, 8, 20, 15, 33, 40");
            Console.WriteLine("So luong so chan tim thay la: " + countEven);
        

            Console.ReadLine();
        }
    }
}