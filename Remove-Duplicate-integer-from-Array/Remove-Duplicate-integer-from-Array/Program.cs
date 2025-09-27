using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Duplicate_integer_from_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your size of array");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            Console.WriteLine("Enter your array elements");//need to enter no like 1 
                                                                                // 2
                                                                                // 3
                                                                                // 4
            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Array after removing duplicate integers");
            for (int i = 0; i < n; i++)
            {
                bool IsDuplicate = false;
                for (int j = 0; j < i; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        IsDuplicate = true;
                        break;
                    }
                }
                if (!IsDuplicate)
                {
                    Console.Write(arr[i] + " "); // Fixed: use Write instead of WriteLine for single line output
                }
            }
            Console.WriteLine(); // Move to next line after printing all numbers
        }
    }
}
