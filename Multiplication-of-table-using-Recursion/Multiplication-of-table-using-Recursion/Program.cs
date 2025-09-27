using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiplication_of_table_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your no");
            int input=int.Parse(Console.ReadLine());
            PrintTable(input, 1);
        }
        static void PrintTable(int n,int i)
        {
            if (i > 10)
                return;
            Console.WriteLine($"{n}*{i}={n * i}");
            PrintTable(n, i + 1);
        }
    }
}
