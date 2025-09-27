using System;

namespace Print_number_triangle_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter rows:");
            int n = Convert.ToInt32(Console.ReadLine());

            PrintTriangle(n);
        }

        static void PrintRow(int n)
        {
            if (n == 0) return;
            PrintRow(n - 1);
            Console.Write(n + " "); // use Write to stay on same line
        }

        static void PrintTriangle(int n, int i = 1)
        {
            if (i > n) return;

            PrintRow(i);
            Console.WriteLine(); //  new line after each row

            PrintTriangle(n, i + 1);
        }
    }
}
