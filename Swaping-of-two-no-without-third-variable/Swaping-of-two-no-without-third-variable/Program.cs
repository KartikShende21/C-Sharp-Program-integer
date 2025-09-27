using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_of_two_no_without_third_variable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Enter your first no");
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your second no");
            b=Convert.ToInt32(Console.ReadLine());

            a = a + b;
            b = a - b;
            a= a - b;

            Console.WriteLine($"After swaping no a={a},b={b}");
        }
    }
}
