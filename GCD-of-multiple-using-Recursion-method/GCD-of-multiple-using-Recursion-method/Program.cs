using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCD_of_multiple_using_Recursion_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 12, 24, 36 };
            Console.WriteLine("GCD="+GCDArray(arr,arr.Length));
        }
        static int GCD(int a,int b)
        {
            if(b==0) return a;
            return GCD(b, a % b);
        }
        static int GCDArray(int[]arr,int n)
        {
            if (n == 1) return arr[0];
            return GCD(arr[n - 1], GCDArray(arr, n - 1));
        }
    }
}
