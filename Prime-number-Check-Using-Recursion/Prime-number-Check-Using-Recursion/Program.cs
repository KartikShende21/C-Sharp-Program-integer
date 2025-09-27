using System;

namespace PrimeNumberRecursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n <= 1)
            {
                Console.WriteLine($"{n} is not a prime number");
            }
            else if (IsPrime(n, 2))
            {
                Console.WriteLine($"{n} is a prime number");
            }
            else
            {
                Console.WriteLine($"{n} is not a prime number");
            }
        }

        // Recursive function
        static bool IsPrime(int n, int i)
        {
            if (i > n / 2)   // base case: no divisor found
                return true;

            if (n % i == 0)  // found a divisor
                return false;

            return IsPrime(n, i + 1);  // check next number
        }
    }
}
