using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Dup_integer_from_array_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Array Elements separated by space:");
            string[] input = Console.ReadLine().Split(' ');
            int[] arr = Array.ConvertAll(input, int.Parse);

            Console.WriteLine("After removing duplicates:");
            RemoveDuplicate(arr, 0);
            Console.WriteLine();
        }

        static void RemoveDuplicate(int[] arr, int index)
        {
            if (index == arr.Length) return;

            bool IsDuplicate = false;
            for (int i = 0; i < index; i++)
            {
                if (arr[index] == arr[i])
                {
                    IsDuplicate = true;
                    break;
                }
            }

            if (!IsDuplicate)
            {
                Console.Write(arr[index] + " ");
            }

            RemoveDuplicate(arr, index + 1);
        }
    }
}
