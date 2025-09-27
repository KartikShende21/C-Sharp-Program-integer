using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haapy_number_find
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int n=Convert.ToInt32(Console.ReadLine());

            while(n!=1&&n!=4)
            {
                n=sumSquers(n);
            }
            Console.WriteLine(n == 1 ? "Happy number " : "Not Happy number ");
        }
        static int sumSquers(int n)
        {
            int sum = 0;
            while(n > 0)
            {
                int d = n % 10;
                sum += d * d;
                n /= 10;
            }
            return sum;
        }
    }
}
//Start with a number n.

//Replace it by the sum of the squares of its digits.

//Repeat until the number becomes 1 (happy) or loops endlessly (not happy)