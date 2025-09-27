using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Largest_Prime_Factor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            int n=Convert.ToInt32(Console.ReadLine());
            int factor = 2, largest = 1;
            while (n > 1)
            {
                if (n % factor == 0)
                {
                    largest = factor;
                    n /= factor;

                }
                else
                {
                    factor++;
                }
            }
            Console.WriteLine("Largest prime factor =" + largest);
        }
    }
}
