using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Convert_Integer_to_Binaray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int n=Convert.ToInt32(Console.ReadLine());

            string binaray = " ";
            while(n>0)
            {
                binaray=(n%2)+binaray;
                n /= 2;
            }
            Console.WriteLine("Binary ="+binaray);
        }
    }
}
