using System;

namespace Big_integer_addition
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = "9874563210123456789";
            string b = "1234567890987456321";
            int i = a.Length - 1, j = b.Length - 1, carry = 0;
            string result = "";

            while (i >= 0 || j >= 0 || carry > 0)
            {
                int x = i >= 0 ? a[i] - '0' : 0;
                int y = j >= 0 ? b[j] - '0' : 0;

                int sum = x + y + carry;
                result = (sum % 10) + result;
                carry = sum / 10;

                i--;
                j--;
            }

            Console.WriteLine("Sum = " + result);
        }
    }
}
