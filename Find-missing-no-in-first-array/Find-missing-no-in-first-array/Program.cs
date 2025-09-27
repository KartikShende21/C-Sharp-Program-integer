using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_first_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 4, 5, 6 };
            int[] arr2 = { 1, 2, 3, 4, 5, 6, 7 };
            int sum1 = 0, sum2 = 0;

            foreach(var sum in arr1)
                sum1+= sum;
            foreach(var sum in arr2)
                sum2+= sum;
            int missing = sum2 - sum1;
            Console.WriteLine("Missing no in first array is:" + missing);
        }
    }
}
