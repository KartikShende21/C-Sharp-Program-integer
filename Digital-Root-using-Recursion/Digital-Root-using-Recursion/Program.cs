using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Root_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number");
            int num=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digital root=" + DigitalRoot(num));
        }
        static int DigitalRoot(int n)
        {
            if (n <10) return n;
            int sum = 0;
            while(n>0)
            {
                sum += n % 10;
                n /= 10;
            }
            return DigitalRoot(sum);
        }
    }
}
//Enter your number
//1234
//Digital root = 1(1 + 2 + 3 + 4 = 10 → 1 + 0 = 1)