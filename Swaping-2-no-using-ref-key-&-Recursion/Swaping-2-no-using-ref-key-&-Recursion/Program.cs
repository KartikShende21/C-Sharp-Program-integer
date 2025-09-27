using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_2_no_using_ref_key___Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("ENter your First no");
            a=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your second no");
            b=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Before swaping:a={a},b={b}");
            SwapingRecursion(ref a, ref b, 1);
            Console.WriteLine($"After swaping :a={a}, b={b}");
        }
        //recursion method
        static void SwapingRecursion(ref int x,ref int y,int count)
        {
            if (count == 0)
                return;
            int temp = x;
            x = y;
            y = temp;

            SwapingRecursion(ref x, ref y, count-1);
        }
    }
}
