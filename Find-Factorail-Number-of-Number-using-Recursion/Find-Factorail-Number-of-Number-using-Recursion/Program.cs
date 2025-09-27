using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_Factorail_Number_of_Number_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int input=Convert.ToInt32(Console.ReadLine());  

            if(input<0)
            {
                Console.WriteLine("Factorial is not define for negative no");
            }
            else
            {
                int result=Factorial(input);
                Console.WriteLine($"Factorial of {input} is {result}");
            }
        }

        static int Factorial(int input)
        {
            if (input == 0 || input == 1)
                return 1;
            else
                return input * Factorial(input - 1);
        }
    }
}
