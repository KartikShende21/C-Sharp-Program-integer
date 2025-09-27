using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Root
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int n = Convert.ToInt32(Console.ReadLine());

            while(n>=10)
            {
                int sum = 0;
                while(n>0)
                {
                    sum += n % 10;
                    n /= 10;
                }
                n = sum;
            }
            Console.WriteLine("Digital roor=" + n);
        }
    }
}
//Enter your number
//1234
//Digital root = 1   (1+2+3+4 = 10 → 1+0 = 1)