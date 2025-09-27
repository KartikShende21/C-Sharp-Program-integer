using System;

namespace Next_Greater_Number_Using_Same_Digits
{
    internal class Program
    {
        static void Swap(char[] arr, int i, int j)
        {
            char temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            char[] arr = Console.ReadLine().ToCharArray();
            int n = arr.Length;

            // Step 1: find the first decreasing digit from the right
            int i = n - 2;
            while (i >= 0 && arr[i] >= arr[i + 1])
                i--;

            if (i < 0)
            {
                Console.WriteLine("Not possible (digits in descending order)");
                return;
            }

            // Step 2: find the smallest digit greater than arr[i] to the right
            int j = n - 1;
            while (arr[j] <= arr[i])
                j--;

            // Step 3: swap
            Swap(arr, i, j);

            // Step 4: reverse the suffix
            Array.Reverse(arr, i + 1, n - i - 1);

            Console.WriteLine("Next greater is = " + new string(arr));
        }
    }
}
