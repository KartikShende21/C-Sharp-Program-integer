using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frequency_of_digit_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int num=Convert.ToInt32(Console.ReadLine());
            int[] freq = new int[10];
            CountDigits(num, freq);
            for (int i = 0; i < 10; i++)
                if (freq[i] > 0)
                    Console.WriteLine(i + "-->" + freq[i]);
        }
        static void CountDigits(int n,int[]freq)
        {
            if (n == 0) return;
            freq[n % 10]++;
            CountDigits(n/10,freq);
        }
    }
}
