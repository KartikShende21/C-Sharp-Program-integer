using System;

namespace Sum_of_factorial_series_1__2__n__using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sum of factorial series = " + SumOfFactorialSeries(n));
        }

        static int Factorial(int n)
        {
            if (n == 0)
                return 1; // ✅ base case
            return n * Factorial(n - 1);
        }

        static int SumOfFactorialSeries(int n)
        {
            if (n == 0) return 0;
            return Factorial(n) + SumOfFactorialSeries(n - 1);
        }
    }
}
