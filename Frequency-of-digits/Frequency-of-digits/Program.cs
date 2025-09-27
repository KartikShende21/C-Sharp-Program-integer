using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frequency_of_digits
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            int n=Convert.ToInt32(Console.ReadLine());
            int[] freq = new int[10];
            while(n>0)
            {
                freq[n % 10]++;
                n /=10;
            }
            for(int i=0;i<10;i++)
                if (freq[i]>0)
                    Console.WriteLine(i + "-->" + freq[i]);
        }
    }
}
