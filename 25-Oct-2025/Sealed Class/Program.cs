using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sealed_Class
{
    sealed class info
    {
        public void datainfo(string name, int age, double salary)
        {
            Console.WriteLine("");
            Console.WriteLine("============================= Data Information =============================");
            Console.WriteLine($"Your Name Is:{name} and Your Age Is:{age} Also Your Salary Is:{salary}");
            Console.WriteLine("============================= End ================================");
            Console.WriteLine("");
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            int age;
            double salary;
            info obj;
            obj = new info();
            Console.WriteLine("");
            Console.WriteLine("============================= Enter Your Data =============================");
            Console.WriteLine("");
            Console.Write("Enter Your Name:");
            name = Console.ReadLine();
            Console.WriteLine("");
            Console.Write("Enter Your Age:");
            age =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Enter Your Salary:");
            salary = Convert.ToDouble(Console.ReadLine());

            obj.datainfo(name, age, salary);


        }
    }
}
