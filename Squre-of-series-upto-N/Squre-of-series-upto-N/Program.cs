using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Squre_of_series_upto_N
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int n=Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            for(int i=1;i<=n;i++)
            {
                sum += i * i;

            }
            Console.WriteLine(sum);
        }
    }
}
