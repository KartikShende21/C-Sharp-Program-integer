using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_array_using_XOR_Bitwise_trick_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 5, 6 };
            int n = arr.Length + 1;
            int xorall = 0, xorarr =0;

            for (int i = 1; i <= n; i++)
                xorall ^= i;

            foreach(int num in arr)
                xorarr ^= num;
            int missing = xorall ^ xorarr;

            Console.WriteLine($"Missing no(XOR Method) : {missing}");
                    

        }
    }
}
