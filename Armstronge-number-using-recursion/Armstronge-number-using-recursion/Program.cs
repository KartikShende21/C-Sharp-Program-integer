using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Armstronge_number_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int num=int.Parse(Console.ReadLine());

            int digits=num.ToString().Length;
            int sum = Armstronge(num, digits);
            if(sum==num)
            {
                Console.WriteLine(num + " " + "Is Armstronge");

            }
            else

                Console.WriteLine(num +"  "+"is not Armstronge");

        }
        static int Armstronge(int n,int pow)
        {
            if (n == 0) return 0;

            int digit = n % 10;
            return (int)Math.Pow(digit, pow) + Armstronge(n / 10, pow);
        }
    }
}
