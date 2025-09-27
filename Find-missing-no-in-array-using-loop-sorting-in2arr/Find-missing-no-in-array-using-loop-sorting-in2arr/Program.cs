using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_array_using_loop_sorting_in2arr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 3, 4, 5, 6 };
            int[] arr2 = { 1, 2, 4, 5, 7 };
            Array.Sort(arr1);
            Array.Sort(arr2);
            int missing = -1;
            for (int i=0;i<arr1.Length;i++)
            {
                if (arr1[i] != arr2[i])
                {
                    missing = arr1[i];
                    break;
                }
                
            }
            if (missing == -1)
                missing = arr1[arr1.Length - 1];
            Console.WriteLine("Missing no is:"+missing);

            //========================================================//
            //int[] arr1 = { 1, 2, 3, 4, 5, 6 };
            //int[] arr2 = { 1, 2, 4, 5, 7 };

            //Array.Sort(arr1);
            //Array.Sort(arr2);

            //int missing = -1;

            //// Compare both arrays
            //for (int i = 0; i < Math.Min(arr1.Length, arr2.Length); i++)
            //{
            //    if (arr1[i] != arr2[i])
            //    {
            //        missing = arr1[i];
            //        Console.WriteLine($"Missing no is {missing} in array2");
            //        return;
            //    }
            //}

            //// If still not found, last element from the bigger array is missing in the smaller one
            //if (arr1.Length > arr2.Length)
            //{
            //    missing = arr1[arr1.Length - 1];
            //    Console.WriteLine($"Missing no is {missing} in array2");
            //}
            //else if (arr2.Length > arr1.Length)
            //{
            //    missing = arr2[arr2.Length - 1];
            //    Console.WriteLine($"Missing no is {missing} in array1");
            //}
            //else
            //{
            //    Console.WriteLine("No number is missing between the arrays.");
            //}
        }
    }
}
