using System;

namespace sum_of_factorial_of_n_series
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                int fact = 1;
                for (int j = 1; j <= i; j++)
                {
                    fact *= j;
                }
                sum += fact;
            }

            Console.WriteLine("Sum of factorial series = " + sum);
        }
    }
}
