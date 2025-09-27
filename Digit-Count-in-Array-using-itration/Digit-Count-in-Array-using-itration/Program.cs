using System;
using System.Linq;

namespace Digit_Count_in_Array_using_iteration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your array (numbers separated by space):");
            int[] arr = Console.ReadLine()
                               .Split(' ')
                               .Select(int.Parse)
                               .ToArray();

            Console.WriteLine("\nDigits count for each number:");
            foreach (int num in arr)
            {
                int count = CountDigits(num);
                Console.WriteLine($"{num} -> {count}");
            }
        }

        static int CountDigits(int n)
        {
            n = Math.Abs(n); // handle negative numbers
            if (n == 0)
                return 1;

            int count = 0;
            while (n > 0)
            {
                n /= 10;
                count++;
            }
            return count;
        }
    }
}
