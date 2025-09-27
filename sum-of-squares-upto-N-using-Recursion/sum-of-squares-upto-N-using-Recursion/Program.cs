using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sum_of_squares_upto_N_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int sum = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sum og square upto n number="+SumSquers(sum));
        }
        static int SumSquers(int sum)
        {
            if (sum == 0) return 0;
            return sum * sum + SumSquers(sum - 1);
        }
    }
}
