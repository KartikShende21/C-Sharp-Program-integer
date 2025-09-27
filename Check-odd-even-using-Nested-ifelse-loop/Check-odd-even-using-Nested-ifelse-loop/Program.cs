using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_odd_even_using_Nested_ifelse_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int input=int.Parse(Console.ReadLine());

            if(input>=0)
            {
                Console.WriteLine("No is Positive");
                if(input%2==0)
                {
                    Console.WriteLine("no is even");

                }
                else
                {
                    Console.WriteLine("no is odd");
                }

            }
            else if(input==0)
            {
                Console.WriteLine("Positive");
            }
            else
            {
                Console.WriteLine("Negative");
            }
        }
    }
}
