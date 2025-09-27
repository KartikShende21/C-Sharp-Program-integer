using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GCD_of_two_number_using_Recursion
{
    internal class Program
    {
        static int GCD(int a,int b)
        {
            if(b==0) return a;  
            return GCD(b,a%b);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first number:");
            int a=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your second number:");
            int b=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("GCD="+GCD(a,b));
        }
    }
}
