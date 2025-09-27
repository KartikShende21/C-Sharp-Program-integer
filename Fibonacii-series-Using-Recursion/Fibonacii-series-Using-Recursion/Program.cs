using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fibonacii_series_Using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int input = Convert.ToInt32(Console.ReadLine());
            {
                Console.WriteLine("Fibonacii series");
                for(int i=0;i<input;i++)
                {
                    Console.WriteLine("Output="+" "+ Fibonacii(i)+" ");
                }
            }
        }
        //recursion functio
        static int Fibonacii(int input)
        {
            if (input == 0)
                return 0;
            else if (input == 1)
                return 1;
            else
                return Fibonacii(input - 1) + Fibonacii(input - 2);
        }
    }
}
