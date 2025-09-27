using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_2_no_use_recursion_without_third_var
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Ente your first no");
            a=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your second no");
            b=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Before swaping:a={a},b={b}");
            swap(ref a, ref b, 0);
            Console.WriteLine($"After swaping:a={a},b={b}");
        }
        static void swap(ref int x,ref int y,int count)
        {
            if (count == 1) return;

            x = x + y;
            y = x - y;
            x= x - y;

            swap (ref x, ref y, count+1);
        }
    }
}
