using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_1array_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 4, 5, 6 };
            int[] arr2 = { 1, 2, 3, 4, 5, 6 };
            int sum1=SumRecursion(arr1,arr1.Length);
            int sum2=SumRecursion(arr2,arr2.Length);
            int missing = sum2 - sum1;

            Console.WriteLine("Missing arreay in first array using recursion method is:"+missing);
        }
        static int SumRecursion(int[]arr,int n)
        {
            if (n == 0)
                return 0;
            return arr[n - 1] + SumRecursion(arr, n - 1);
        }
    }
}
