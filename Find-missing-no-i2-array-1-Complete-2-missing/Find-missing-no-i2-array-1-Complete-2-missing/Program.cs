using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_i2_array_1_Complete_2_missing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2,3,4,5, 6 };
            int[] arr2 = { 1,2,4,5,6 };
            int sum1 = 0, sum2 = 0;
            foreach (var num in arr1)
                sum1 += num;
            foreach(var num in arr2)
                sum2 += num;
            int missing = sum1 - sum2;
            if (arr1.Length > arr2.Length)
                Console.WriteLine($"Missing no is {missing} in array2");
            else if (arr2.Length > arr1.Length)
                Console.WriteLine($"Missing no is {missing} in array1");
            else
                Console.WriteLine("No number is missing in either array.");
        }
    }
}
