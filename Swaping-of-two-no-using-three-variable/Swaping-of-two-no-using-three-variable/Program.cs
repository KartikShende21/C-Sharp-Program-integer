using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_of_two_no_using_three_variable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, temp;
            Console.WriteLine("Enter your first no");
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your second no");
            b=Convert.ToInt32(Console.ReadLine());

            temp = a;
            a = b;
            b = temp;

            Console.WriteLine($"After swaping of no a={a},b={b}");
        }
    }
}
