using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FInd_missing_no_in_array_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 5, 6 };
            int n=arr.Length+1;
            int totalsum = n * (n + 1) / 2;
            int arrsum = SumRecursion(arr, arr.Length);
            int missing = totalsum - arrsum;
            Console.WriteLine($"Missing no (using Recursion Method):{missing}");
        }
        static int SumRecursion(int[] arr, int n)
        {
            if(n==0) return 0;

            return arr[n-1]+SumRecursion(arr, n-1);
        }
    }
}
