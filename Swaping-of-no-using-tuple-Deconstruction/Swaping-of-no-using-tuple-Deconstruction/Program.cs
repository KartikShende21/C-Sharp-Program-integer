using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_of_no_using_tuple_Deconstruction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a,b;
            Console.WriteLine("Enter your first no");
            a=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your second no");
            b=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Before swaping:a={a},b={b}");
            (a, b) = (b, a);
            Console.WriteLine($"After swaping : a={a},b={b}");
        }
    }
}
