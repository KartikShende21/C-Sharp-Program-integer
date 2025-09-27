using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiplication_of_table
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter your no");
            //int n = Convert.ToInt32(Console.ReadLine());

            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine($"{n}*{i}={n*i}");
            //}
            Console.WriteLine("Enter your no");
            int n=Convert.ToInt32(Console.ReadLine());
            int temp =0;
            for(int i=1;i<=10;i++)
            {
                temp = n * i;
                Console.WriteLine($"{n}*{i}="+ temp);
            }
           
        }


    }
}
