using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Number_Reverse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int input=int.Parse(Console.ReadLine());

            int revesed = 0;
            while(input>0)
            {
                int digit = input % 10;
                revesed = revesed * 10 + digit;
                input = input / 10;
            }
            Console.WriteLine("Reversed number is ="+revesed);
        }
    }
}
