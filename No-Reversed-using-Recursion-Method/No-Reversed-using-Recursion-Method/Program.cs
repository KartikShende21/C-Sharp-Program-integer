using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace No_Reversed_using_Recursion_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int input=int.Parse(Console.ReadLine());

            int Revesed=Rev(input);
            Console.WriteLine("Revesed number using recursion="+Revesed);

        }
        //recursion function
        static int Rev(int num,int rev=0)
        {
            if (num == 0)
                return rev;
            rev = rev * 10 + num % 10;
            return Rev(num / 10,rev);
        }
    }
}
