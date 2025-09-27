using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factorial_number_find
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number");
            int input=Convert.ToInt32(Console.ReadLine());

            int fact = 1;
            for(int i=1;i<=input;i++)
            {
                fact = fact * i;
            }
            Console.WriteLine($"Factorial of {input} is={fact}");
        }
    }
}
