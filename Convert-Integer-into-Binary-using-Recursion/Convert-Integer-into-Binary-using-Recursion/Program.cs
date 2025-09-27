using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Convert_Integer_into_Binary_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int num=Convert.ToInt32(Console.ReadLine());
            Console.Write("Binary no is=");

            ToBinary(num);
        }
        static void ToBinary(int num)
        {
            if(num == 0) return ;
            ToBinary(num / 2);
            
            Console.Write(num % 2);
            
        }
    }
}
