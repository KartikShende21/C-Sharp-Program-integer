using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_no_using_recursion_but_without_ref_key
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Enter your First no");
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your second no");
            b=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Before Waping :a={a},b={b}");
            (a, b) = SwapingRecursion(a, b, 1);
            Console.WriteLine($"After swaping :a={a},b={b}");
        }
        static (int,int)SwapingRecursion(int a, int b, int count)
        {
            if (count == 0)
                return (a,b);
            int temp = a;
            a = b;
            b = temp;
            return SwapingRecursion(a, b, count - 1);
        }
    }
}
