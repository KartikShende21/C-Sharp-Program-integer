using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Largest_orime_factor_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            int num=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Largest prime factor is:"+LargestPrimeFactor(num));
        }
        static int LargestPrimeFactor(int n,int factor=2)
        {
            if(n==1) return factor;
            if(n%factor==0) return LargestPrimeFactor(n/factor, factor);
            return LargestPrimeFactor(n, factor + 1);
        }
    }
}
