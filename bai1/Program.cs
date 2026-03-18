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
            Console.WriteLine("Bai 1: Tao danh sach va them 5 so bat ky");
            Console.WriteLine("======================================");

            // 1. Tao List<int>
            List<int> danhSachSo = new List<int>();

            // 2. Them 5 so bat ky
            danhSachSo.Add(10);
            danhSachSo.Add(25);
            danhSachSo.Add(7);
            danhSachSo.Add(18);
            danhSachSo.Add(99);

            // 3. In cac phan tu ra man hinh
            Console.WriteLine("Cac phan tu co trong danh sach la:");
            foreach (int so in danhSachSo)
            {
                Console.WriteLine("- So: " + so);
            }

            Console.ReadLine();
        }
    }
}