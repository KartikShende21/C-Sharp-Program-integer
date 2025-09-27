using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Armstronge_number_find
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your number");
            int input=int.Parse(Console.ReadLine());

            int original = input;
            int digits = input.ToString().Length;
            int sum = 0;
            while (input > 0)
            {
                int digit = input % 10;
                sum += (int)Math.Pow(digit, digits);
                input /= 10;

            }
            if(sum==original)
            {
                Console.WriteLine("This is Armstronge no");

            }
            else
            {
                Console.WriteLine("this is not arnstronge no");
            }

        }
    }
}
