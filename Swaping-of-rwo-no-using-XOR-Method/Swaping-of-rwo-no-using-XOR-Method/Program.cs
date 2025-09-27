using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_of_rwo_no_using_XOR_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Enter your First no");
            a=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("ENter your second no");
            b=Convert.ToInt32(Console.ReadLine());

            a = a ^ b; 
            b = b ^ a;
            a = a ^ b;
            Console.WriteLine($"After swaping : a={a},b={b}");
        }
    }
}
