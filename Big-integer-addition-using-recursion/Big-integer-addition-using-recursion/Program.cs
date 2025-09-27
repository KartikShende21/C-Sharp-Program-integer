using System;

namespace Big_integer_addition_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = "1234567890987456321";
            string b = "9874563210123654789";

            Console.WriteLine("Sum = " + AddString(a, b));
        }

        static string AddString(string a, string b)
        {
            // Start recursion from the last index
            return AddRecursive(a, b, a.Length - 1, b.Length - 1, 0);
        }

        static string AddRecursive(string a, string b, int i, int j, int carry)
        {
            // Base case: both indices are negative and no carry
            if (i < 0 && j < 0 && carry == 0)
                return "";

            int x = i >= 0 ? a[i] - '0' : 0;
            int y = j >= 0 ? b[j] - '0' : 0;
            int sum = x + y + carry;

            // Recurse for previous digits
            return AddRecursive(a, b, i - 1, j - 1, sum / 10) + (sum % 10);
        }
    }
}
