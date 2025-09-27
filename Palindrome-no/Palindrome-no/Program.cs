using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palindrome_no
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int input=Convert.ToInt32(Console.ReadLine());

            int rev = 0;
            int original=input;
            while(input !=0)
            {
                rev = (rev * 10) + (input % 10);
                input /= 10;
            }
            if(rev==original)
            {
                Console.WriteLine("This is Palindrome Number");
            }
            else
            {
                Console.WriteLine("Not Palindrome no");
            }
        }
    }
}
