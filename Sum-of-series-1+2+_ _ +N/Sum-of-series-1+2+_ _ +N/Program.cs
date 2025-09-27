using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sum_of_series_1_2______N
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter no");
            int n = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= n; i++)
                sum += i;
            Console.WriteLine(sum);
        }
    }
}
