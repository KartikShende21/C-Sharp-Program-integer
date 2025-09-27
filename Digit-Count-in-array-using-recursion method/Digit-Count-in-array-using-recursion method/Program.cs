using System;

namespace Digit_Count_in_array_using_recursion_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers separated by space:");
            string[] parts = Console.ReadLine().Split(' ');

            Console.WriteLine("\nDigits count for each number:");
            foreach (string part in parts)
            {
                int num = int.Parse(part);
                int count = CountDigits(num);
                Console.WriteLine($"Number = {num}, Digits = {count}");
            }
        }

        // recursion function
        static int CountDigits(int num)
        {
            if (num == 0)
                return 1; // 0 has 1 digit
            num = Math.Abs(num); // handle negative numbers
            if (num < 10)
                return 1;
            return 1 + CountDigits(num / 10);
        }
    }
}
