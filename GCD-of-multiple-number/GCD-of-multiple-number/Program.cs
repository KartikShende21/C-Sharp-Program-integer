using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCD_of_multiple_number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 12, 24, 36 };
            int gcd = arr[0];
            for (int i = 1; i < arr.Length; i++)
                gcd = GCD(gcd,arr[i]);
            Console.WriteLine("GCD=" + gcd);
        }
        static int GCD(int a,int b)
        {
            while(b!=0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return a;
        }
    }
}
