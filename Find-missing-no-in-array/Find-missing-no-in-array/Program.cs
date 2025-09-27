using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 4, 5, 6 };
            Console.WriteLine("Array Element");
            foreach (var num in arr)
                Console.Write(num + " ");
            int n = arr.Length + 1;
            int totalsum = n * (n + 1) / 2;
            int arrsum = 0;
            foreach (var num in arr)
                arrsum += num;
            int Missinginteger = totalsum - arrsum;
            Console.WriteLine($"Missing integer in array is:{Missinginteger}");
        }
    }
}
