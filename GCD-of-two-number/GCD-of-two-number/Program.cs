using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCD_of_two_number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            int b=Convert.ToInt32(Console.ReadLine());

            while(b!=0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            Console.WriteLine("GCD=" + a);
        }
    }
}
