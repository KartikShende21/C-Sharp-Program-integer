using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palindrome_Check_Using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int input = Convert.ToInt32(Console.ReadLine());

            int rev = Revesed(input, 0);
            if(input == rev)
            {
                Console.WriteLine("This is palindrome number");
            }
            else
            {
                Console.WriteLine("THis is not Palindrome number");
            }

        }
        //recursion function
        static int Revesed(int input, int rev)
        {
            if(input==0)
                return rev;
            return Revesed(input / 10, rev * 10 + input % 10);

        }
    }
}
