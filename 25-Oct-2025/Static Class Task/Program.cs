using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25_Oct_2025
{
    static class grocery
    {
        public static string pname;
        public static double pprice;

        public static void data()
        {
            Console.WriteLine($"Product Name Is: {pname} and Product Price Is: {pprice}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            grocery.pname = "TpLink-300";
            grocery.pprice = 800.00;

            grocery.data();
        }
    }
}
