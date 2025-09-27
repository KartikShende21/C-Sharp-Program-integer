using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sum_of_serie_1_2_N_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sum of series="+SumSeries(n));
        }
        static int SumSeries(int n)
        {
            if(n==0) return 0;
            return n + SumSeries(n - 1);
        }
    }
}
