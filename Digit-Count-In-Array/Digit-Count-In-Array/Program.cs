using System;

namespace Digit_Count_In_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers separated by space:");
            string input = Console.ReadLine();

            // Convert input string to integer array
            string[] parts = input.Split(' ');
            int[] arr = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                arr[i] = int.Parse(parts[i]);
            }

            Console.WriteLine("\nDigits count in array:");
            for (int i = 0; i < arr.Length; i++)
            {
                int num = arr[i];
                int count = 0;

                if (num == 0)
                    count = 1;
                else
                {
                    while (num != 0)
                    {
                        count++;
                        num = num / 10;
                    }
                }

                Console.WriteLine("Number = " + arr[i] + ", Digits = " + count);
            }
        }
    }
}
